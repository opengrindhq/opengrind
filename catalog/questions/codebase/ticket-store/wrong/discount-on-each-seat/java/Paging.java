import java.util.List;

/** Splitting a list of results into the pages the shop shows. */
final class Paging {
    private Paging() {}

    /** The first and last positions, counting from 0, on page `page` of `size` results. Pages count from 1. */
    static int[] pageBounds(int page, int size) {
        int first = (page - 1) * size;
        int last = first + size - 1;
        return new int[] {first, last};
    }

    /** The items on one page. A page past the end, or a page or size below 1, is empty. */
    static <T> List<T> pageOf(List<T> items, int page, int size) {
        if (page < 1 || size < 1) return List.of();
        int[] bounds = pageBounds(page, size);
        int first = Math.min(bounds[0], items.size());
        int last = Math.min(bounds[1] + 1, items.size());
        return items.subList(first, last);
    }
}
