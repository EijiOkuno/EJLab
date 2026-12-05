using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EjLab;
using EjLab.Services;

// Blazor WebAssembly ホストを作成する
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// 画面のルートコンポーネントを登録
// #app … アプリ本体
// head::after … <title> などを書き込むための出口
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 静的ファイル（JSON など）を取るための HttpClient
// BaseAddress はサイトのルート（例: http://localhost:5188/）
builder.Services.AddScoped(sp =>
	new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// プロジェクト情報サービス（Projects.json）
builder.Services.AddScoped<ProjectService>();

// 記事情報サービス（Reports.json / BlogPosts.json）
builder.Services.AddScoped<ArticleService>();

// ホストを組み立ててアプリを起動する
await builder.Build().RunAsync();