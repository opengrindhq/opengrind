class Solution {
    public int numBusesToDestination(int[][] routes, int source, int target) {
        if (source == target) return 0;
        Map<Integer, List<Integer>> busesAt = new HashMap<>();
        for (int b = 0; b < routes.length; b++) {
            for (int stop : routes[b]) {
                busesAt.computeIfAbsent(stop, k -> new ArrayList<>()).add(b);
            }
        }
        int[] rides = new int[routes.length];  // 0 means not boarded yet
        Set<Integer> seen = new HashSet<>();
        seen.add(source);
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        for (int b : busesAt.getOrDefault(source, new ArrayList<>())) {
            rides[b] = 1;
            queue.add(b);
        }
        while (!queue.isEmpty()) {
            int b = queue.poll();
            for (int stop : routes[b]) {
                if (stop == target) return rides[b];
                if (!seen.add(stop)) continue;
                for (int nb : busesAt.getOrDefault(stop, new ArrayList<>())) {
                    if (rides[nb] == 0) {
                        rides[nb] = rides[b] + 1;
                        queue.add(nb);
                    }
                }
            }
        }
        return -1;
    }
}
