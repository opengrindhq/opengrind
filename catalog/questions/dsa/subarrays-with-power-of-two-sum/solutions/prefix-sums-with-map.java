class Solution {
    public List<List<Integer>> powerOfTwoSubarrays(int[] nums) {
        long[] prefix = new long[nums.length + 1];
        for (int i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
        long total = prefix[nums.length];
        List<Long> powers = new ArrayList<>();
        for (long p = 1; p <= total; p *= 2) powers.add(p);
        Map<Long, List<Integer>> seen = new HashMap<>();
        seen.computeIfAbsent(0L, k -> new ArrayList<>()).add(0);
        List<int[]> found = new ArrayList<>();
        for (int j = 1; j < prefix.length; j++) {
            long s = prefix[j];
            int end = j - 1;
            for (long p : powers) {
                if (p > s) break;
                long need = s - p;
                List<Integer> starts = seen.getOrDefault(need, List.of());
                for (int start : starts) found.add(new int[]{start, end});
            }
            seen.computeIfAbsent(s, k -> new ArrayList<>()).add(j);
        }
        found.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        List<List<Integer>> result = new ArrayList<>();
        for (int[] pair : found) result.add(List.of(pair[0], pair[1]));
        return result;
    }
}
