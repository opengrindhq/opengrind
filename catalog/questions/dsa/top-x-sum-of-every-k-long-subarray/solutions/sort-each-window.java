class Solution {
    public long[] findXSum(int[] nums, int k, int x) {
        int n = nums.length;
        long[] result = new long[n - k + 1];
        for (int start = 0; start + k <= n; start++) {
            Map<Integer, Integer> counts = new HashMap<>();
            for (int i = start; i < start + k; i++) counts.merge(nums[i], 1, Integer::sum);
            // Highest count first; on equal counts, the bigger value first.
            List<int[]> ranked = new ArrayList<>();
            for (Map.Entry<Integer, Integer> e : counts.entrySet()) ranked.add(new int[] {e.getValue(), e.getKey()});
            ranked.sort((a, b) -> a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));
            long total = 0;
            for (int r = 0; r < x && r < ranked.size(); r++) {
                total += (long) ranked.get(r)[0] * ranked.get(r)[1];
            }
            result[start] = total;
        }
        return result;
    }
}
