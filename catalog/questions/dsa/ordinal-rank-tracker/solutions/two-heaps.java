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

    // top holds the best places returned so far, with the worst of them on top.
    private final PriorityQueue<Place> top = new PriorityQueue<>(SORTracker::worstFirst);
    // rest holds every other place, with the best of them on top.
    private final PriorityQueue<Place> rest = new PriorityQueue<>((a, b) -> worstFirst(b, a));

    public SORTracker() {}

    public void add(String name, int score) {
        top.offer(new Place(name, score));
        rest.offer(top.poll());
    }

    public String get() {
        Place best = rest.poll();
        top.offer(best);
        return top.peek().name;
    }
}
