import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The made-up site: the links on each page, and how often each page was fetched. */
class FakeFetcher implements Fetcher {
    private final Map<String, List<String>> pages = new HashMap<>();
    private final Map<String, Integer> fetches = new HashMap<>();

    void addPage(String url, List<String> links) {
        String key = UrlRules.normalize(url);
        if (!key.isEmpty()) pages.put(key, new ArrayList<>(links));
    }

    public List<String> fetch(String url) {
        fetches.merge(url, 1, Integer::sum);
        return new ArrayList<>(pages.getOrDefault(url, List.of()));
    }

    int count(String url) {
        return fetches.getOrDefault(UrlRules.normalize(url), 0);
    }
}
