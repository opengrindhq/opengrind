class Solution {
    public int minKBitFlips(int[] nums, int k) {
        int n = nums.length;
        int[] flipped = new int[n];
        int activeFlips = 0;
        int ans = 0;
        for (int i = 0; i < n; i++) {
            if (i >= k) {
                activeFlips ^= flipped[i - k];
            }
            int current = nums[i] ^ activeFlips;
            if (current == 0) {
                if (i + k > n) {
                    return -1;
                }
                flipped[i] = 1;
                activeFlips ^= 1;
                ans++;
            }
        }
        return ans;
    }
}
