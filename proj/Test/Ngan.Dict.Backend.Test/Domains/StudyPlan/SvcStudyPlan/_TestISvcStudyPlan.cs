using Ngan.Dict.Core.Shared.StudyPlan.Models.Po.PreFilter;
using Ngan.Dict.Core.Shared.StudyPlan.Models.Po.StudyPlan;
using Ngan.Dict.Core.Shared.StudyPlan.Models.Po.WeightArg;
using Ngan.Dict.Core.Shared.StudyPlan.Models.Po.WeightCalculator;
using Ngan.Dict.Core.Shared.StudyPlan.Svc;
using Ngan.Dict.Core.Shared.User.Models.Po.User;
using Ngan.Dict.Core.Shared.User.UserCtx;
using Ngan.Dict.Core.Infra;
using Tsinswreng.CsJson;
using Tsinswreng.CsSql;
using Tsinswreng.CsTreeTest;
using Ngan.Dict.Core.Tools.Json;

namespace Ngan.Dict.Backend.Test.Domains.StudyPlan;

public partial class TestISvcStudyPlan: Tester{
	IdUser _ownerA = new IdUser();
	IdUser _ownerB = new IdUser();
	str _token = "";

	readonly List<IdStudyPlan> _studyPlanIds = [];
	readonly List<IdWeightArg> _weightArgIds = [];
	readonly List<IdWeightCalculator> _weightCalculatorIds = [];
	readonly List<IdPreFilter> _preFilterIds = [];

	readonly ISvcStudyPlan SvcStudyPlan = GetRSvc<ISvcStudyPlan>();
	readonly IRepo<PoStudyPlan, IdStudyPlan> RepoStudyPlan = GetRSvc<IRepo<PoStudyPlan, IdStudyPlan>>();
	readonly IRepo<PoWeightArg, IdWeightArg> RepoWeightArg = GetRSvc<IRepo<PoWeightArg, IdWeightArg>>();
	readonly IRepo<PoWeightCalculator, IdWeightCalculator> RepoWeightCalculator = GetRSvc<IRepo<PoWeightCalculator, IdWeightCalculator>>();
	readonly IRepo<PoPreFilter, IdPreFilter> RepoPreFilter = GetRSvc<IRepo<PoPreFilter, IdPreFilter>>();
	readonly IJsonSerializer JsonS = GetRSvc<IJsonSerializer>();


	public override void Init(){
		TestNode.Ordered = true;




		this.AddTestCase(nameof(TestISvcStudyPlan) + "StudyPlan_Setup_InsertSeedData", async(o)=>{
			await InsertSeedData();
			return NIL;
		});

		RegisterPageStudyPlan();
		RegisterPagePreFilter();
		RegisterPageWeightArg();
		RegisterPageWeightCalculator();
		RegisterBatAddPreFilter();
		RegisterBatAddWeightArg();
		RegisterBatAddWeightCalculator();
		RegisterConflictErrCases();
		RegisterCurStudyPlanApis();
		RegisterBuiltinAndEnsureApis();
		RegisterUpdateSoftDeleteAndRestoreApis();
		RegisterDirectImplementedMethods();
		RegisterSyncWeightArg();
		RegisterSyncWeightCalculator();
		RegisterSyncPreFilter();
		RegisterSyncStudyPlan();
		this.AddTestCase(nameof(TestISvcStudyPlan) + "StudyPlan_Cleanup_AllInsertedData", async(o)=>{
			await CleanupData();
			return NIL;
		});

	}

	Task<TRtn> RunNoTxn<TRtn>(Func<IDbFnCtx, Task<TRtn>> Fn){
		IDbFnCtx Ctx = new DbFnCtx();
		return Fn(Ctx);
	}

	static async IAsyncEnumerable<T> AsyE<T>(params T[] Items){
		foreach(var I in Items){
			yield return I;
		}
	}

	static async Task<List<T>> ToList<T>(IAsyncEnumerable<T>? Asy){
		if(Asy is null){
			return [];
		}
		var R = new List<T>();
		await foreach(var x in Asy){
			R.Add(x);
		}
		return R;
	}

	IUserCtx MkUser(IdUser UserId){
		return new UserCtx{UserId = UserId};
	}

	IDbUserCtx MkUserCtx(IdUser UserId){
		return new DbUserCtx(MkUser(UserId));
	}

	async Task InsertSeedData(){
		_ownerA = new IdUser();
		_ownerB = new IdUser();
		_token = "ut_sp_page_" + Guid.NewGuid().ToString("N");

		await RunNoTxn(async(Ctx)=>{
			var studyPlans = new[]{
				new PoStudyPlan{Id = new IdStudyPlan(), Owner = _ownerA, UniqName = _token + "_sp_a_1", Descr = "a1", BizUpdatedAt = 1001},
				new PoStudyPlan{Id = new IdStudyPlan(), Owner = _ownerA, UniqName = _token + "_sp_a_2", Descr = "a2", BizUpdatedAt = 1002},
				new PoStudyPlan{Id = new IdStudyPlan(), Owner = _ownerA, UniqName = "sp_a_3_" + _token, Descr = "a3", BizUpdatedAt = 1003},
				new PoStudyPlan{Id = new IdStudyPlan(), Owner = _ownerB, UniqName = _token + "_sp_b_1", Descr = "b1", BizUpdatedAt = 1004},
			};
			var weightArgs = new[]{
				new PoWeightArg{Id = new IdWeightArg(), Owner = _ownerA, UniqName = _token + "_wa_a_1", Descr = "a1", BizUpdatedAt = 2001},
				new PoWeightArg{Id = new IdWeightArg(), Owner = _ownerA, UniqName = _token + "_wa_a_2", Descr = "a2", BizUpdatedAt = 2002},
				new PoWeightArg{Id = new IdWeightArg(), Owner = _ownerA, UniqName = "wa_a_3_" + _token, Descr = "a3", BizUpdatedAt = 2003},
				new PoWeightArg{Id = new IdWeightArg(), Owner = _ownerB, UniqName = _token + "_wa_b_1", Descr = "b1", BizUpdatedAt = 2004},
			};
			var weightCalculators = new[]{
				new PoWeightCalculator{Id = new IdWeightCalculator(), Owner = _ownerA, UniqName = _token + "_wc_a_1", Descr = "a1"},
				new PoWeightCalculator{Id = new IdWeightCalculator(), Owner = _ownerA, UniqName = _token + "_wc_a_2", Descr = "a2"},
				new PoWeightCalculator{Id = new IdWeightCalculator(), Owner = _ownerA, UniqName = "wc_a_3_" + _token, Descr = "a3"},
				new PoWeightCalculator{Id = new IdWeightCalculator(), Owner = _ownerB, UniqName = _token + "_wc_b_1", Descr = "b1"},
			};
			var preFilters = new[]{
				new PoPreFilter{Id = new IdPreFilter(), Owner = _ownerA, UniqName = _token + "_pf_a_1", Descr = "a1", BizUpdatedAt = 3001},
				new PoPreFilter{Id = new IdPreFilter(), Owner = _ownerA, UniqName = _token + "_pf_a_2", Descr = "a2", BizUpdatedAt = 3002},
				new PoPreFilter{Id = new IdPreFilter(), Owner = _ownerA, UniqName = "pf_a_3_" + _token, Descr = "a3", BizUpdatedAt = 3003},
				new PoPreFilter{Id = new IdPreFilter(), Owner = _ownerB, UniqName = _token + "_pf_b_1", Descr = "b1", BizUpdatedAt = 3004},
			};

			await RepoStudyPlan.OrdAdd(Ctx, AsyE(studyPlans), CT.None);
			await RepoWeightArg.OrdAdd(Ctx, AsyE(weightArgs), CT.None);
			await RepoWeightCalculator.OrdAdd(Ctx, AsyE(weightCalculators), CT.None);
			await RepoPreFilter.OrdAdd(Ctx, AsyE(preFilters), CT.None);

			_studyPlanIds.Clear();
			_studyPlanIds.AddRange(studyPlans.Select(x=>x.Id));
			_weightArgIds.Clear();
			_weightArgIds.AddRange(weightArgs.Select(x=>x.Id));
			_weightCalculatorIds.Clear();
			_weightCalculatorIds.AddRange(weightCalculators.Select(x=>x.Id));
			_preFilterIds.Clear();
			_preFilterIds.AddRange(preFilters.Select(x=>x.Id));
			return NIL;
		});
	}

	async Task CleanupData(){
		await RunNoTxn(async(Ctx)=>{
			if(_studyPlanIds.Count > 0){
				await RepoStudyPlan.OrdHardDelById(Ctx, AsyE(_studyPlanIds.ToArray()), CT.None);
			}
			if(_weightArgIds.Count > 0){
				await RepoWeightArg.OrdHardDelById(Ctx, AsyE(_weightArgIds.ToArray()), CT.None);
			}
			if(_weightCalculatorIds.Count > 0){
				await RepoWeightCalculator.OrdHardDelById(Ctx, AsyE(_weightCalculatorIds.ToArray()), CT.None);
			}
			if(_preFilterIds.Count > 0){
				await RepoPreFilter.OrdHardDelById(Ctx, AsyE(_preFilterIds.ToArray()), CT.None);
			}
			return NIL;
		});
	}

}
