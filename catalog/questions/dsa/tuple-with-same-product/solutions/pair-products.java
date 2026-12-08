class Solution {
    public int tupleSameProduct(int[] nums) {
        Map<Integer, Integer> ways = new HashMap<>();
        for (int i = 0; i < nums.length; i++)
            for (int j = i + 1; j < nums.length; j++)
                ways.merge(nums[i] * nums[j], 1, Integer::sum);

        int total = 0;
        for (int k : ways.values()) total += 4 * k * (k - 1);
        return total;
    }
}
