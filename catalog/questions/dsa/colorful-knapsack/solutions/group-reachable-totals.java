class Solution {
    public int fillKnapsack(int m, int capacity, int[] weights, int[] colors) {
        List<List<Integer>> groups = new ArrayList<>();
        for (int c = 0; c < m; c++) groups.add(new ArrayList<>());
        for (int i = 0; i < weights.length; i++) {
            groups.get(colors[i] - 1).add(weights[i]);
        }
        boolean[] reachable = new boolean[capacity + 1];
        reachable[0] = true;
        for (List<Integer> group : groups) {
            if (group.isEmpty()) return -1;
            boolean[] following = new boolean[capacity + 1];
            for (int t = 0; t <= capacity; t++) {
                if (!reachable[t]) continue;
                for (int w : group) {
                    int total = t + w;
                    if (total <= capacity) following[total] = true;
                }
            }
            reachable = following;
        }
        for (int best = capacity; best >= 0; best--) {
            if (reachable[best]) return capacity - best;
        }
        return -1;
    }
}
