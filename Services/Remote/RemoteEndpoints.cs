using System;
using System.Net.Http;

namespace TWChatOverlay.Services
{
    /// <summary>
    /// 원격 데이터/릴리스 엔드포인트를 한 곳에서 관리합니다.
    /// (기존에 5~6개 서비스에 하드코딩되어 있던 URL을 통합)
    /// </summary>
    internal static class RemoteEndpoints
    {
        // === 데이터 저장소 (raw content, TWHomeDB) ===
        public const string DataRepoOwner = "TWHome-Git";
        public const string DataRepoName = "TWHomeDB";
        public const string DataRawBase = "https://raw.githubusercontent.com/" + DataRepoOwner + "/" + DataRepoName + "/main/";

        // 원본 파일명의 대소문자/확장자를 그대로 보존해야 함(raw 호스트는 경로가 대소문자 구분)
        public const string DropItem = DataRawBase + "DropItem.Json";
        public const string BossTimer = DataRawBase + "BossTimer.json";
        // 2027-01-01 talesdb.xyz 서비스 종료 대비: 에타 랭킹은 우리 테일즈 포켓(GitHub Pages)의 평문 JSON을 본다.
        // ※ 앱은 응답 본문을 gzip 해제하지 않으므로 db/22.bin 같은 gzip 파일이 아니라 평문 .json 이어야 한다.
        public const string EtaRanking = TalesPocketBase + "data/eta/eta_ranking.json";
        public const string Manifest = DataRawBase + "manifest.json";
        public const string RecaptureSupplyImage = DataRawBase + "Recapture%20supplies.png";

        // === 테일즈 포켓 (GitHub Pages) ===
        // 에타 랭킹 JSON(평문 UTF-8)과 'TW DB' 메뉴 버튼이 여는 홈페이지.
        // 경로: <base>/data/eta/eta_ranking.json — tales-pocket 저장소 루트의 data/eta/eta_ranking.json.
        public const string TalesPocketBase = "https://ggomde89-glitch.github.io/Tales-poket/";
        public const string TwPageUrl = TalesPocketBase;

        // === 앱 저장소 (GitHub API, 자동 업데이트용) ===
        // 패치본의 업데이트 확인·다운로드는 우리 저장소의 릴리스를 본다. 새 저장소 이름이 다르면 AppRepoName 도 맞춘다.
        public const string AppRepoOwner = "ggomde89-glitch";
        public const string AppRepoName = "TWChatOverlay-Public-";
        public const string LatestReleaseApi = "https://api.github.com/repos/" + AppRepoOwner + "/" + AppRepoName + "/releases/latest";
        // 프리릴리즈(베타) 포함 목록 — 수동 업데이트에서 사용. /releases/latest는 프리릴리즈를 제외한다.
        public const string ReleaseListApi = "https://api.github.com/repos/" + AppRepoOwner + "/" + AppRepoName + "/releases?per_page=10";

        // === 공용 HTTP 클라이언트 ===
        // RemoteJsonCacheClient 소비자(보스 타이머·드롭 아이템·에타 순위·manifest)가 함께 쓴다. 공유 인스턴스이므로 Dispose 하지 않는다.
        public static readonly HttpClient SharedHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(5)
        };
    }
}
