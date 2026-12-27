import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.PriorityQueue;

class TopMovies {
    private static class Entry {
        final int count;
        final String movie;

        Entry(int count, String movie) {
            this.count = count;
            this.movie = movie;
        }
    }

    private final int k;
    // movie -> its number of ratings now, always up to date
    private final Map<String, Integer> counts = new HashMap<>();
    // One entry for every rating, highest count first, then the smaller name. Some are out of date.
    private final PriorityQueue<Entry> heap = new PriorityQueue<>((a, b) ->
        a.count != b.count ? Integer.compare(b.count, a.count) : a.movie.compareTo(b.movie));

    TopMovies(int k) {
        this.k = k;
    }

    public void rate(String movie) {
        int count = counts.merge(movie, 1, Integer::sum);
        heap.add(new Entry(count, movie));
    }

    public List<String> top() {
        List<Entry> kept = new ArrayList<>();
        while (!heap.isEmpty() && kept.size() < k) {
            Entry entry = heap.peek();
            int stored = entry.count;
            int now = counts.get(entry.movie);
            heap.poll();
            // An entry is up to date only if it holds the movie's count now.
            if (stored == now) kept.add(entry);
        }
        // The kept entries are still good, so they go back for the next call.
        heap.addAll(kept);
        List<String> names = new ArrayList<>();
        for (Entry entry : kept) names.add(entry.movie);
        return names;
    }
}
