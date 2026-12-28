class Solution {
    public int[] constructArray(int n, int k) {
        int[] ans = new int[n];
        int size = 0;
        // The numbers below the block climb in order. Their gaps are all 1, which the block gives anyway.
        for (int v = 1; v < n - k; v++) {
            ans[size++] = v;
        }
        // The last k + 1 numbers alternate between the lowest and highest left, so their gaps are k down to 1.
        int lo = n - k, hi = n, remaining = k + 1;
        boolean takeLow = true;
        while (remaining > 0) {
            if (takeLow) {
                ans[size++] = lo;
                lo++;
            } else {
                ans[size++] = hi;
                hi--;
            }
            remaining--;
            takeLow = !takeLow;
        }
        return ans;
    }
}
