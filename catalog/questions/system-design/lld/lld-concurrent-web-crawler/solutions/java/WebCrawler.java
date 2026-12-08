import java.util.List;

/** The class the tests call. It only passes calls along. */
class WebCrawler {
    private final FakeFetcher fetcher;
    private final CrawlJob job;

    WebCrawler(String startUrl, int threads) {
        this.fetcher = new FakeFetcher();
        this.job = new CrawlJob(startUrl, threads, fetcher);
    }

    void addPage(String url, String[] links) {
        fetcher.addPage(url, List.of(links));
    }

    String[] crawl() {
        return job.run().toArray(new String[0]);
    }

    int fetchCount(String url) {
        return fetcher.count(url);
    }

    String normalize(String url) {
        return UrlRules.normalize(url);
    }

    String nextUrl(int worker) {
        return job.nextUrl(worker);
    }

    int finish(int worker) {
        return job.finish(worker);
    }

    int pending() {
        return job.pending();
    }

    void exclude(String prefix) {
        job.exclude(prefix);
    }
}
