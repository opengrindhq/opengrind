class Solution {
    public int[] solveQueries(int[] nums, int[] queries) {
        int n = nums.length;
        Map<Integer, List<Integer>> positions = new HashMap<>();
        for (int index = 0; index < n; index++) {
            positions.computeIfAbsent(nums[index], k -> new ArrayList<>()).add(index);
        }
        int[] best = new int[n];
        Arrays.fill(best, -1);
        for (List<Integer> group : positions.values()) {
            int m = group.size();
            if (m < 2) continue;
            for (int t = 0; t < m; t++) {
                int i = group.get(t);
                int after = group.get((t + 1) % m);
                int before = group.get((t - 1 + m) % m);
                int forward = (after - i + n) % n;
                int backward = (i - before + n) % n;
                best[i] = Math.min(forward, backward);
            }
        }
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) answers[k] = best[queries[k]];
        return answers;
    }
}
