class Solution {
    public boolean withinSixDegrees(List<List<String>> movies, String a, String b) {
        if (a.equals(b)) return true;
        Map<String, List<Integer>> moviesOf = new HashMap<>(); // each actor's movies, by position
        for (int i = 0; i < movies.size(); i++) {
            for (String actor : movies.get(i)) {
                moviesOf.computeIfAbsent(actor, k -> new ArrayList<>()).add(i);
            }
        }
        boolean[] opened = new boolean[movies.size()];
        Map<String, Integer> stepsTo = new HashMap<>(); // everyone reached so far, with their fewest steps from a
        stepsTo.put(a, 0);
        List<String> frontier = new ArrayList<>(); // the actors reached in the round before
        frontier.add(a);
        for (int steps = 1; steps <= 6; steps++) {
            List<String> reached = new ArrayList<>();
            for (String actor : frontier) {
                for (int i : moviesOf.getOrDefault(actor, Collections.emptyList())) {
                    if (opened[i]) continue;
                    opened[i] = true;
                    for (String other : movies.get(i)) {
                        if (other.equals(b)) return true;
                        if (stepsTo.putIfAbsent(other, steps) == null) reached.add(other);
                    }
                }
            }
            frontier = reached;
        }
        return false;
    }
}
