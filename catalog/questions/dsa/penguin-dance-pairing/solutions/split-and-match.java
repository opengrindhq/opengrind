class Solution {
    public int maxDancePairs(int[] males, int[] females) {
        return matchCount(heights(males, true), heights(females, false))
                + matchCount(heights(females, true), heights(males, false));
    }

    // Absolute heights of the entries whose sign matches `taller`.
    private int[] heights(int[] values, boolean taller) {
        int count = 0;
        for (int v : values) if ((v > 0) == taller) count++;
        int[] out = new int[count];
        int k = 0;
        for (int v : values) if ((v > 0) == taller) out[k++] = Math.abs(v);
        return out;
    }

    private int matchCount(int[] small, int[] big) {
        Arrays.sort(small);
        Arrays.sort(big);
        int p = 0;
        for (int x : big) {
            if (p < small.length && small[p] < x) p++;
        }
        return p;
    }
}
