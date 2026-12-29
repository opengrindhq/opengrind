class Solution {
    public long minPrefixDistinctSum(int[] nums) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : nums) freq.merge(x, 1, Integer::sum);
        List<Integer> counts = new ArrayList<>(freq.values());
        counts.sort(Collections.reverseOrder());
        long n = nums.length, total = 0, placed = 0;
        for (int c : counts) {
            long counted = n - placed;
            total += counted;
            placed += c;
        }
        return total;
    }
}
