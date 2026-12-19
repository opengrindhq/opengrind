class Solution {
    public int[] countBits(int n) {
        int[] ans = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            int count = 0;
            int x = i;
            while (x != 0) {
                count += x & 1;  // add the lowest bit
                x >>= 1;         // then drop it
            }
            ans[i] = count;
        }
        return ans;
    }
}
