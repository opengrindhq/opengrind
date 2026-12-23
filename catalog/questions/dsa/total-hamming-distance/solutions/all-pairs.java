class Solution {
    public int totalHammingDistance(int[] nums) {
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int diff = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
                int distance = Integer.bitCount(diff);
                total += distance;
            }
        }
        return total;
    }
}
