import java.util.ArrayList;
import java.util.List;

/** Says whether a plain URL belongs to the crawl: the start's host, and not under an excluded path. */
class Scope {
    private final String host;
    private final List<String> excluded = new ArrayList<>();

    Scope(String host) {
        this.host = host;
    }

    boolean allows(String url) {
        if (!UrlRules.host(url).equals(host)) return false;
        String path = UrlRules.path(url);
        for (String prefix : excluded) {
            if (path.startsWith(prefix)) return false;
        }
        return true;
    }

    void exclude(String prefix) {
        if (prefix.startsWith("/") && !excluded.contains(prefix)) excluded.add(prefix);
    }
}
