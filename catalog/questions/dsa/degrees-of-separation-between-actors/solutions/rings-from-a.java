class Solution {
    public boolean withinSixDegrees(List<List<String>> movies, String a, String b) {
        if (a.equals(b)) return true;
        Map<String, List<Integer>> moviesOf = new HashMap<>();
        for (int i = 0; i < movies.size(); i++) {
            for (String actor : movies.get(i)) {
                moviesOf.computeIfAbsent(actor, k -> new ArrayList<>()).add(i);
            }
        }
        boolean[] used = new boolean[movies.size()];
        Set<String> seen = new HashSet<>();
        seen.add(a);
        List<String> frontier = new ArrayList<>();
        frontier.add(a);
        for (int round = 0; round < 6; round++) {
            List<String> next = new ArrayList<>();
            for (String actor : frontier) {
                for (int i : moviesOf.getOrDefault(actor, Collections.emptyList())) {
                    if (used[i]) continue;
                    used[i] = true;
                    for (String other : movies.get(i)) {
                        if (other.equals(b)) return true;
                        if (seen.add(other)) next.add(other);
                    }
                }
            }
            frontier = next;
        }
        return false;
    }
}
