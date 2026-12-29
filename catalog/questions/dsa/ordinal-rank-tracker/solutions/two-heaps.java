class SORTracker {
    private static class Place {
        final String name;
        final int score;

        Place(String name, int score) {
            this.name = name;
            this.score = score;
        }
    }

    // Puts the lower-ranked place first.
    private static int worstFirst(Place a, Place b) {
        if (a.score != b.score) return Integer.compare(a.score, b.score);
        return b.name.compareTo(a.name);
    }

    // top holds the best k places after k queries, with the worst of them on top.
    private final PriorityQueue<Place> top = new PriorityQueue<>(SORTracker::worstFirst);
    // rest holds every other place, with the best of them on top.
    private final PriorityQueue<Place> rest = new PriorityQueue<>((a, b) -> worstFirst(b, a));

    public SORTracker() {}

    public void add(String name, int score) {
        // The new place joins the best side, and the worst place there crosses to the rest.
        top.offer(new Place(name, score));
        Place moved = top.poll();
        rest.offer(moved);
    }

    public String get() {
        // The best of the rest crosses to the best side, which now ends at the position asked for.
        Place best = rest.poll();
        top.offer(best);
        return top.peek().name;
    }
}
