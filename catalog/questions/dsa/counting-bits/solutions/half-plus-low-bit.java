class Solution {
    public int[] countBits(int n) {
        int[] ans = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            int half = i >> 1;  // i with its last bit dropped: smaller, so its count is already in ans
            int low = i & 1;    // the last bit that was dropped
            int count = ans[half] + low;
            ans[i] = count;
        }
        return ans;
    }
}
