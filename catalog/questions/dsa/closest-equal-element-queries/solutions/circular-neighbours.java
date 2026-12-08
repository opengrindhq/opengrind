class Solution {
    public int[] solveQueries(int[] nums, int[] queries) {
        int n = nums.length;
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int i = 0; i < n; i++) {
            positions.computeIfAbsent(nums[i], k -> new ArrayList<>()).add(i);
        }
        int[] best = new int[n];
        Arrays.fill(best, -1);
        for (List<Integer> group : positions.values()) {
            int m = group.size();
            if (m < 2) continue;
            for (int t = 0; t < m; t++) {
                int i = group.get(t);
                int forward = ((group.get((t + 1) % m) - i) % n + n) % n;
                int backward = ((i - group.get((t - 1 + m) % m)) % n + n) % n;
                best[i] = Math.min(forward, backward);
            }
        }
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) answers[k] = best[queries[k]];
        return answers;
    }
}
