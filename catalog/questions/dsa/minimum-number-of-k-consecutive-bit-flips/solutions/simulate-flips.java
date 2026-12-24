class Solution {
    public int minKBitFlips(int[] nums, int k) {
        int[] arr = nums.clone();
        int n = arr.length;
        int ans = 0;
        for (int i = 0; i < n; i++) {
            if (arr[i] == 0) {
                if (i + k > n) {
                    return -1;
                }
                for (int j = i; j < i + k; j++) {
                    arr[j] ^= 1;
                }
                ans++;
            }
        }
        return ans;
    }
}
