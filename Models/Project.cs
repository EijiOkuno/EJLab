namespace EjLab.Models;

/// <summary>
/// 1件の制作物情報。
/// wwwroot/data/Projects.json の各要素と対応する。
/// </summary>
public class Project
{
	/// <summary>URL用ID（例: myfinance） /projects/{slug}</summary>
	public string Slug { get; set; } = string.Empty;
	/// <summary>プロジェクト名</summary>
	public string Title { get; set; } = string.Empty;
	/// <summary>キャッチコピー</summary>
	public string Tagline { get; set; } = string.Empty;
	/// <summary>一覧・カード用の短い説明</summary>
	public string Summary { get; set; } = string.Empty;
	/// <summary>詳細ページ用の概要文</summary>
	public string Description { get; set; } = string.Empty;
	/// <summary>開発背景・目的</summary>
	public string Background { get; set; } = string.Empty;
	/// <summary>カテゴリー（例: Utility）</summary>
	public string Category { get; set; } = string.Empty;
	/// <summary>開発状況（Planning / InDevelopment / Completed）</summary>
	public ProjectStatus Status { get; set; }
	/// <summary>使用技術一覧</summary>
	public List<string> Technologies { get; set; } = new();
	/// <summary>詳細ページ「主な機能」に出すテキスト一覧</summary>
	public List<string> Features { get; set; } = new();
	/// <summary>システム構成の説明</summary>
	public string Architecture { get; set; } = string.Empty;
	/// <summary>課題と解決</summary>
	public string Challenges { get; set; } = string.Empty;
	/// <summary>今後の改善予定</summary>
	public string FuturePlans { get; set; } = string.Empty;
	/// <summary>学んだこと</summary>
	public string Learnings { get; set; } = string.Empty;
	/// <summary>画像パス（wwwroot からの相対パス）</summary>
	public string ImagePath { get; set; } = string.Empty;
	/// <summary>画像の代替テキスト</summary>
	public string ImageAlt { get; set; } = string.Empty;
	/// <summary>GitHub URL（未公開なら null または空）</summary>
	public string? GitHubUrl { get; set; }
	/// <summary>デモURL（未公開なら null または空）</summary>
	public string? DemoUrl { get; set; }
	/// <summary>トップの Featured に出すか</summary>
	public bool IsFeatured { get; set; }
	/// <summary>一覧の並び順（小さいほど先）</summary>
	public int SortOrder { get; set; }
	/// <summary>全体進捗パーセント（カード・詳細のバー表示用）</summary>
	public int Progress { get; set; }
	/// <summary>開発工程の進捗行</summary>
	public List<ProgressItem> Phases { get; set; } = new();
	/// <summary>機能ごとの進捗行</summary>
	public List<ProgressItem> FeatureProgress { get; set; } = new();
	/// <summary>関連レポートの slug 一覧（詳細の Related Reports 用）</summary>
	public List<string> RelatedReportSlugs { get; set; } = new();
}