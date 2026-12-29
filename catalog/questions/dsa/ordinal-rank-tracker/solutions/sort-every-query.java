class SORTracker {
    private record Place(String name, int score) {}

    private final List<Place> places = new ArrayList<>();  // in the order they were added
    private int asked = 0;                                 // how many get calls so far

    public SORTracker() {}

    public void add(String name, int score) {
        places.add(new Place(name, score));
    }

    public String get() {
        asked++;
        // Higher score first; on a tie, the smaller name first.
        List<Place> ranking = new ArrayList<>(places);
        ranking.sort((a, b) -> {
            if (a.score() != b.score()) return Integer.compare(b.score(), a.score());
            return a.name().compareTo(b.name());
        });
        return ranking.get(asked - 1).name();
    }
}
