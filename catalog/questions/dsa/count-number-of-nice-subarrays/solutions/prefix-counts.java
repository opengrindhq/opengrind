class Solution {
    public int numberOfSubarrays(int[] nums, int k) {
        int[] seen = new int[nums.length + 1];
        seen[0] = 1;
        int odd = 0;
        int count = 0;
        for (int x : nums) {
            odd += x % 2;
            if (odd >= k) {
                count += seen[odd - k];
            }
            seen[odd]++;
        }
        return count;
    }
}
