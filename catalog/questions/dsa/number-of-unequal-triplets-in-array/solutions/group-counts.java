class Solution {
    public int unequalTriplets(int[] nums) {
        Map<Integer, Integer> count = new HashMap<>();
        for (int value : nums) {
            int size = count.getOrDefault(value, 0) + 1;
            count.put(value, size);
        }
        long one = 0, two = 0, three = 0;
        for (int c : count.values()) {
            // Update the largest first so each value is used at most once.
            long newTriples = two * c;
            three += newTriples;
            long newPairs = one * c;
            two += newPairs;
            one += c;
        }
        return (int) three;
    }
}
