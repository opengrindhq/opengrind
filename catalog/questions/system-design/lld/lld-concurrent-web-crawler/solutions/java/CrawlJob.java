import java.util.List;

/** Runs the crawl: hands pages to workers, fetches outside the lock, and claims the new links. */
class CrawlJob {
    private final Fetcher fetcher;
    private final int threads;
    private final Frontier frontier;
    private final String start;
    private final Scope scope;

    CrawlJob(String startUrl, int threads, Fetcher fetcher) {
        this.fetcher = fetcher;
        this.threads = Math.max(1, threads);
        this.frontier = new Frontier();
        this.start = UrlRules.normalize(startUrl);
        this.scope = new Scope(UrlRules.host(start));
        if (!start.isEmpty()) frontier.claim(start);
    }

    String nextUrl(int worker) {
        if (worker < 1 || worker > threads) return "";
        return frontier.take(worker);
    }

    /** Fetches the worker's page, claims its new links, and returns how many were queued. */
    int finish(int worker) {
        if (worker < 1 || worker > threads) return -1;
        String url = frontier.current(worker);
        if (url.isEmpty()) return -1;
        int added = 0;
        for (String link : fetcher.fetch(url)) {
            String page = UrlRules.normalize(link);
            if (!page.isEmpty() && scope.allows(page) && frontier.claim(page)) added++;
        }
        frontier.release(worker);
        return added;
    }

    /** Lets every worker take turns until no page is queued or being fetched, then lists the pages, sorted. */
    List<String> run() {
        while (frontier.pending() > 0) {
            for (int worker = 1; worker <= threads; worker++) {
                if (frontier.busy(worker)) finish(worker);
            }
            for (int worker = 1; worker <= threads; worker++) nextUrl(worker);
        }
        return frontier.visitedSorted();
    }

    int pending() {
        return frontier.pending();
    }

    void exclude(String prefix) {
        scope.exclude(prefix);
    }
}
