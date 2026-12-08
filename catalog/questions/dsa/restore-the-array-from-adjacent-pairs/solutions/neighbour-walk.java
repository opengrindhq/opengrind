class Solution {
    public int[] restoreArray(int[][] adjacentPairs) {
        Map<Integer, List<Integer>> neighbours = new HashMap<>();
        for (int[] p : adjacentPairs) {
            neighbours.computeIfAbsent(p[0], k -> new ArrayList<>()).add(p[1]);
            neighbours.computeIfAbsent(p[1], k -> new ArrayList<>()).add(p[0]);
        }

        // The two ends of the row are the values with only one neighbour. Start from the smaller end.
        int cur = Integer.MAX_VALUE;
        for (Map.Entry<Integer, List<Integer>> entry : neighbours.entrySet()) {
            if (entry.getValue().size() == 1) cur = Math.min(cur, entry.getKey());
        }

        int n = adjacentPairs.length + 1;
        int[] result = new int[n];
        result[0] = cur;
        Integer prev = null;
        for (int i = 1; i < n; i++) {
            // Step to the neighbour we did not just come from.
            int next = cur;
            for (int v : neighbours.get(cur)) {
                if (prev == null || v != prev) {
                    next = v;
                    break;
                }
            }
            result[i] = next;
            prev = cur;
            cur = next;
        }
        return result;
    }
}
