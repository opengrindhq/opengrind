import java.util.List;

/** Gets the links on one page. The crawl knows only this. */
interface Fetcher {
    List<String> fetch(String url);
}
