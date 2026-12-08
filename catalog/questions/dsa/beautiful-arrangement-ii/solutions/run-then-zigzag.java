class Solution {
    public int[] constructArray(int n, int k) {
        int[] ans = new int[n];
        int size = 0;
        for (int v = 1; v < n - k; v++) {
            ans[size++] = v;
        }
        int lo = n - k, hi = n;
        boolean takeLow = true;
        while (lo <= hi) {
            ans[size++] = takeLow ? lo++ : hi--;
            takeLow = !takeLow;
        }
        return ans;
    }
}
