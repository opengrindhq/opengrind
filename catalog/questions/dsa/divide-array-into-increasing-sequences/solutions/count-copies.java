class Solution {
    public String divideIntoIncreasing(int[] nums, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        int most = 0;
        for (int x : nums) {
            most = Math.max(most, counts.merge(x, 1, Integer::sum));
        }
        return (long) most * k <= nums.length ? "YES" : "NO";
    }
}
