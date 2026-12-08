import java.util.List;

/** Allows a song only if every rule in the chain does. */
class FilterChain implements Filter {
    private final List<Filter> filters;

    FilterChain(List<Filter> filters) {
        this.filters = filters;
    }

    @Override
    public boolean allows(Song song) {
        for (Filter filter : filters) {
            if (!filter.allows(song)) {
                return false;
            }
        }
        return true;
    }
}
