class Solution {
    public int unequalTriplets(int[] nums) {
        Map<Integer, Long> count = new HashMap<>();
        for (int x : nums) {
            count.merge(x, 1L, Long::sum);
        }
        long one = 0, two = 0, three = 0;
        for (long c : count.values()) {
            three += two * c;
            two += one * c;
            one += c;
        }
        return (int) three;
    }
}
