import java.util.*;

/** The links of each page the test lists; the harness may limit the calls to getUrls. */
class HtmlParser {
    private final Map<String, String[]> links;
    private final long limit;
    private long calls;
    // The first call past the limit: it fails the test even if the code catches it.
    private RuntimeException overrun;

    private void count(String name) {
        if (limit >= 0 && ++calls > limit) {
            RuntimeException e = new IllegalStateException("called " + name + " more than " + limit + " times");
            if (overrun == null) overrun = e;
            throw e;
        }
    }

    HtmlParser(Map<String, String[]> links, long limit) {
        this.links = links;
        this.limit = limit;
    }

    public List<String> getUrls(String url) {
        count("getUrls");
        String[] page = links.get(url);
        return page == null ? new ArrayList<>() : new ArrayList<>(Arrays.asList(page));
    }
}
