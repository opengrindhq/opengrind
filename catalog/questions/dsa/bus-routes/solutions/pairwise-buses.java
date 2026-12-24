class Solution {
    public int numBusesToDestination(int[][] routes, int source, int target) {
        if (source == target) return 0;
        List<Set<Integer>> stops = new ArrayList<>();
        for (int[] r : routes) {
            Set<Integer> served = new HashSet<>();
            for (int stop : r) served.add(stop);
            stops.add(served);
        }
        int[] rides = new int[routes.length];  // 0 means not boarded yet
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        for (int i = 0; i < routes.length; i++) {
            if (stops.get(i).contains(source)) {
                rides[i] = 1;
                queue.add(i);
            }
        }
        while (!queue.isEmpty()) {
            int b = queue.poll();
            if (stops.get(b).contains(target)) return rides[b];
            for (int other = 0; other < routes.length; other++) {
                if (rides[other] == 0 && !Collections.disjoint(stops.get(b), stops.get(other))) {
                    rides[other] = rides[b] + 1;
                    queue.add(other);
                }
            }
        }
        return -1;
    }
}
