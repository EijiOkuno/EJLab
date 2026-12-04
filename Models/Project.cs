namespace EjLab.Models;

/// <summary>
/// 1件の制作物情報。
/// Projects.json の各要素と対応する。
/// 一覧・詳細・トップの Featured 表示で共通利用する。
/// </summary>
public class Project
{
	/// <summary>
	/// URL用の識別子（例: "myfinance"）。
	/// /projects/{slug} で詳細ページを開くときに使う。
	/// </summary>
	public string Slug { get; set; } = string.Empty;
	
	/// <summary>プロジェクト名</summary>
	public string Title { get; set; } = string.Empty;
	
	/// <summary>キャッチコピー（詳細ページの見出し下など）</summary>
	public string Tagline { get; set; } = string.Empty;
	
	/// <summary>一覧・カード用の短い概要</summary>
	public string Summary { get; set; } = string.Empty;
	
	/// <summary>詳細ページ用の詳しい概要</summary>
	public string Description { get; set; } = string.Empty;
	
	/// <summary>開発背景・目的</summary>
	public string Background { get; set; } = string.Empty;
	
	/// <summary>カテゴリー（例: Web Application）</summary>
	public string Category { get; set; } = string.Empty;
	
	/// <summary>開発状況</summary>
	public ProjectStatus Status { get; set; }
	
	/// <summary>使用技術の一覧</summary>
	public List<string> Technologies { get; set; } = new();
	
	/// <summary>主な機能の一覧</summary>
	public List<string> Features { get; set; } = new();
	
	/// <summary>システム構成の説明</summary>
	public string Architecture { get; set; } = string.Empty;
	
	/// <summary>技術的な課題と解決方法</summary>
	public string Challenges { get; set; } = string.Empty;
	
	/// <summary>今後の改善予定</summary>
	public string FuturePlans { get; set; } = string.Empty;
	
	/// <summary>学んだこと</summary>
	public string Learnings { get; set; } = string.Empty;
	
	/// <summary>
	/// 一覧・詳細で使う画像パス。
	/// wwwroot からの相対パス（例: "images/projects/myfinance.png"）
	/// </summary>
	public string ImagePath { get; set; } = string.Empty;
	
	/// <summary>画像の代替テキスト（アクセシビリティ用）</summary>
	public string ImageAlt { get; set; } = string.Empty;
	
	/// <summary>GitHub URL（未公開なら空文字）</summary>
	public string? GitHubUrl { get; set; }
	
	/// <summary>デモサイト URL（未公開なら空文字）</summary>
	public string? DemoUrl { get; set; }
	
	/// <summary>トップの Featured Projects に出すかどうか</summary>
	public bool IsFeatured { get; set; }
	
	/// <summary>一覧での表示順（小さいほど先）</summary>
	public int SortOrder { get; set; }
}