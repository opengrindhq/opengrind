class RecommendationIndex {
    private int[] ratings;
    private List<List<Integer>> links = new ArrayList<>();

    public RecommendationIndex(int[] ratings) {
        this.ratings = ratings;
        for (int i = 0; i < ratings.length; i++) links.add(new ArrayList<>());
    }

    private Set<Integer> group(int start) {
        Set<Integer> seen = new HashSet<>();
        List<Integer> frontier = List.of(start);
        seen.add(start);
        while (!frontier.isEmpty()) {
            // One link further out, leaving out the movies already seen.
            List<Integer> next = new ArrayList<>();
            for (int x : frontier) {
                for (int y : links.get(x)) {
                    if (seen.add(y)) next.add(y);
                }
            }
            frontier = next;
        }
        return seen;
    }

    public boolean addSimilarity(int a, int b) {
        Set<Integer> group = group(a);
        links.get(a).add(b);
        links.get(b).add(a);
        return !group.contains(b);
    }

    public int[] recommend(int movie, int k) {
        Set<Integer> group = group(movie);
        List<Integer> others = new ArrayList<>();
        for (int m : group) {
            if (m != movie) others.add(m);
        }
        others.sort((x, y) -> ratings[x] != ratings[y] ? Integer.compare(ratings[y], ratings[x]) : Integer.compare(x, y));
        int[] result = new int[Math.min(k, others.size())];
        for (int i = 0; i < result.length; i++) result[i] = others.get(i);
        return result;
    }
}
