class Solution {
    public int numberOfArithmeticSlices(int[] nums) {
        int n = nums.length;
        List<Map<Long, Long>> ways = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            ways.add(new HashMap<>());
        }
        long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                long d = (long) nums[i] - nums[j];
                long extend = ways.get(j).getOrDefault(d, 0L);
                total += extend;
                ways.get(i).merge(d, extend + 1, Long::sum);
            }
        }
        return (int) total;
    }
}
