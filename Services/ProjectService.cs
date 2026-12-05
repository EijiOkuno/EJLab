using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using EjLab.Models;

namespace EjLab.Services;

/// <summary>
/// プロジェクト情報の読み込み・検索を担当するサービス。
/// Blazor WASM ではサーバーAPIが無いため、wwwroot 配下の JSON を HttpClient で取得する。
/// </summary>
public class ProjectService
{
	private readonly HttpClient _httpClient;

	// 一度読み込んだ結果を保持し、ページ遷移のたびに再取得しない
	private List<Project>? _cache;

	public ProjectService(HttpClient http)
	{
		_httpClient = http;
	}

	/// <summary>
	/// 全プロジェクトを SortOrder 順で取得する。
	/// </summary>
	public async Task<IReadOnlyList<Project>> GetProjectsAsync()
	{
			var projects = await LoadAsync();
			return projects
					.OrderBy(p => p.SortOrder)
					.ToList();
	}

	/// <summary>
	/// トップページの Featured だけを取得する。
	/// </summary>
	public async Task<IReadOnlyList<Project>> GetFeaturedProjectsAsync()
	{
		var projects = await LoadAsync();
    return projects
				.Where(p => p.IsFeatured)
				.OrderBy(p => p.SortOrder)
				.ToList();
	}

	/// <summary>
	/// slug から1件取得する。見つからなければ null。
	/// </summary>
	public async Task<Project?> GetProjectAsync(string slug)
	{
		var projects = await LoadAsync();
		return projects.FirstOrDefault(p =>
			string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
	}

	/// <summary>
	/// JSON を読み込み、キャッシュする。
	/// </summary>
	private async Task<List<Project>> LoadAsync()
	{
		// すでに読み込み済みならキャッシュを返す
		if (_cache is not null) return _cache;
		
		// enum を文字列で読めるようにする設定
		var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
		{
			Converters = { new JsonStringEnumConverter() }
		};

		// wwwroot/data/Projects.json を取得してデシリアライズ
		var projects = await _httpClient.GetFromJsonAsync<List<Project>>(
			"data/Projects.json",
			jsonOptions);

		// 取得失敗時は空リストにして画面側で扱いやすくする
		_cache = projects ?? new List<Project>();
		return _cache;
	}
}