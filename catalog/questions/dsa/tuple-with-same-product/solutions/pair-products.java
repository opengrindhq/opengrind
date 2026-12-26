class Solution {
    public int tupleSameProduct(int[] nums) {
        Map<Integer, Integer> ways = new HashMap<>(); // product -> how many pairs multiply to it
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int product = nums[i] * nums[j];
                ways.merge(product, 1, Integer::sum);
            }
        }
        int total = 0;
        for (int k : ways.values()) {
            int added = 4 * k * (k - 1); // k first pairs, k - 1 second pairs, two orders inside each
            total += added;
        }
        return total;
    }
}
