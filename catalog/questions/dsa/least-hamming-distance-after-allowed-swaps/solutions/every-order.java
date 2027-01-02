class Solution {
    public int leastHammingDistance(int[] source, int[] target, int[][] allowedSwaps) {
        int n = source.length;
        List<int[]> orders = new ArrayList<>(); // every order found, in the order we try them
        Set<String> seen = new HashSet<>();
        orders.add(source);
        seen.add(Arrays.toString(source));
        int best = n;
        for (int at = 0; at < orders.size(); at++) { // the list grows while we walk it
            int[] cur = orders.get(at);
            int distance = 0;
            for (int i = 0; i < n; i++) {
                if (cur[i] != target[i]) distance++;
            }
            best = Math.min(best, distance);
            for (int[] pair : allowedSwaps) {
                int a = pair[0], b = pair[1];
                int[] order = cur.clone();
                order[a] = cur[b];
                order[b] = cur[a];
                if (seen.add(Arrays.toString(order))) orders.add(order);
            }
        }
        return best;
    }
}
