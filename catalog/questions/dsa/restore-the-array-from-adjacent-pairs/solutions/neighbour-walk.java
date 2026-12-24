class Solution {
    public int[] restoreArray(int[][] adjacentPairs) {
        Map<Integer, List<Integer>> neighbours = new HashMap<>();
        for (int[] p : adjacentPairs) {
            int a = p[0], b = p[1];
            List<Integer> nearA = neighbours.computeIfAbsent(a, k -> new ArrayList<>());
            List<Integer> nearB = neighbours.computeIfAbsent(b, k -> new ArrayList<>());
            nearA.add(b);
            nearB.add(a);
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
            List<Integer> near = neighbours.get(cur);
            int nxt = cur;
            for (int v : near) {
                if (prev == null || v != prev) {
                    nxt = v;
                    break;
                }
            }
            result[i] = nxt;
            prev = cur;
            cur = nxt;
        }
        return result;
    }
}
