using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using EjLab.Models;

namespace EjLab.Services;

/// <summary>
/// Reports / Blog の記事データを読み込むサービス。
/// wwwroot/data 配下の JSON を HttpClient で取得し、画面へ渡す。
/// </summary>
public class ArticleService
{
	// JSON 取得に使う HTTP クライアント（DI から注入）
	private readonly HttpClient _httpClient;
	// レポート一覧のキャッシュ（何度も JSON を取りに行かないため）
	private List<Article>? _reports;
	// ブログ一覧のキャッシュ
	private List<Article>? _blogs;

	// JSON 読み込み時の共通設定
	// （今回の記事JSONに enum は少ないが、ProjectService と同様に揃えておく）
	private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
	{
		Converters = { new JsonStringEnumConverter() }
	};

	/// <summary>
	/// コンストラクタ。
	/// Program.cs で登録した HttpClient がここに渡される。
	/// </summary>
	public ArticleService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	// =========================
	// Reports（開発レポート）
	// =========================

	/// <summary>
	/// レポート全件を SortOrder 順で返す。
	/// </summary>
	public async Task<IReadOnlyList<Article>> GetReportsAsync()
	{
		// JSON から読み込み（またはキャッシュ利用）
		var items = await LoadReportsAsync();

		// 表示順で並べ替えて返す
		return items.OrderBy(x => x.SortOrder).ToList();
	}

	/// <summary>
	/// トップページ用。最新レポートを先頭から指定件数だけ返す。
	/// </summary>
	public async Task<IReadOnlyList<Article>> GetLatestReportsAsync(int take = 3)
	{
		var items = await GetReportsAsync();
		return items.Take(take).ToList();
	}

	/// <summary>
	/// slug でレポート1件を探す。見つからなければ null。
	/// </summary>
	public async Task<Article?> GetReportBySlugAsync(string slug)
	{
		var items = await LoadReportsAsync();

		// 大文字小文字を無視して一致する記事を探す
		return items.FirstOrDefault(x =>
			string.Equals(x.Slug, slug, StringComparison.OrdinalIgnoreCase));
  }

	/// <summary>
	/// 指定 slug 群に一致するレポートだけを返す。
	/// プロジェクト詳細の「Related Reports」で使う。
	/// </summary>
	public async Task<IReadOnlyList<Article>> GetReportsBySlugsAsync(IEnumerable<string> slugs)
	{
		// 検索用に HashSet 化（高速・大文字小文字無視）
		var set = slugs.ToHashSet(StringComparer.OrdinalIgnoreCase);

		var items = await LoadReportsAsync();
		
		return items
			.Where(x => set.Contains(x.Slug))
			.OrderBy(x => x.SortOrder)
			.ToList();
	}

	// =========================
	// Blog（ブログ）
	// =========================

	/// <summary>
	/// ブログ全件を SortOrder 順で返す。
	/// </summary>
	public async Task<IReadOnlyList<Article>> GetBlogsAsync()
	{
		var items = await LoadBlogsAsync();
		return items.OrderBy(x => x.SortOrder).ToList();
	}
	
	/// <summary>
	/// トップページ用。最新ブログを先頭から指定件数だけ返す。
	/// </summary>
	public async Task<IReadOnlyList<Article>> GetLatestBlogsAsync(int take = 3)
	{
		var items = await GetBlogsAsync();
		return items.Take(take).ToList();
	}

	/// <summary>
	/// slug でブログ1件を探す。見つからなければ null。
	/// </summary>
	public async Task<Article?> GetBlogBySlugAsync(string slug)
	{
		var items = await LoadBlogsAsync();

		return items.FirstOrDefault(x =>
			string.Equals(x.Slug, slug, StringComparison.OrdinalIgnoreCase));
	}

	// =========================
	// JSON 読み込み（内部処理）
	// =========================
	
	/// <summary>
	/// Reports.json を読み込み、結果をキャッシュする。
	/// </summary>
	private async Task<List<Article>> LoadReportsAsync()
	{
		// すでに読み済みなら再利用
		if (_reports is not null) return _reports;

		// wwwroot/data/Reports.json を取得して Article のリストへ変換
		_reports = await _httpClient.GetFromJsonAsync<List<Article>>(
				"data/Reports.json",
				JsonOptions)
			?? new List<Article>(); // 失敗時は空リスト
		
		return _reports;
	}
	
	/// <summary>
	/// BlogPosts.json を読み込み、結果をキャッシュする。
	/// </summary>
	private async Task<List<Article>> LoadBlogsAsync()
	{
		// すでに読み済みなら再利用
		if (_blogs is not null) return _blogs;

		// wwwroot/data/BlogPosts.json を取得して Article のリストへ変換
		_blogs = await _httpClient.GetFromJsonAsync<List<Article>>(
				"data/BlogPosts.json",
				JsonOptions)
			?? new List<Article>(); // 失敗時は空リスト
		
		return _blogs;
	}

}