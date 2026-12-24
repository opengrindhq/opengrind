class Solution {
    public int numBusesToDestination(int[][] routes, int source, int target) {
        if (source == target) return 0;
        Set<Integer> seen = new HashSet<>();
        seen.add(source);
        Set<Integer> reached = new HashSet<>();
        reached.add(source);
        boolean[] ridden = new boolean[routes.length];
        int rides = 0;
        while (!reached.isEmpty()) {
            rides++;
            Set<Integer> frontier = reached;  // board from the last round's new stops
            reached = new HashSet<>();
            for (int b = 0; b < routes.length; b++) {
                if (ridden[b] || !servesAny(routes[b], frontier)) continue;
                ridden[b] = true;
                for (int stop : routes[b]) {
                    if (stop == target) return rides;
                    if (seen.add(stop)) reached.add(stop);
                }
            }
        }
        return -1;
    }

    private boolean servesAny(int[] stops, Set<Integer> frontier) {
        for (int stop : stops) {
            if (frontier.contains(stop)) return true;
        }
        return false;
    }
}
