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
    private final Map<String, Integer> counts = new HashMap<>();
    // Highest count first, then name ascending.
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
            Entry entry = heap.poll();
            if (counts.get(entry.movie) == entry.count) kept.add(entry);
        }
        heap.addAll(kept);
        List<String> names = new ArrayList<>();
        for (Entry entry : kept) names.add(entry.movie);
        return names;
    }
}
