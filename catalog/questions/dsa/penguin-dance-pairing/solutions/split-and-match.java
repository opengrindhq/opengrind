class Solution {
    public int maxDancePairs(int[] males, int[] females) {
        int[] maleTaller = heights(males, true);
        int[] maleShorter = heights(males, false);
        int[] femaleTaller = heights(females, true);
        int[] femaleShorter = heights(females, false);

        Arrays.sort(maleTaller);
        Arrays.sort(maleShorter);
        Arrays.sort(femaleTaller);
        Arrays.sort(femaleShorter);
        return countPairs(maleTaller, femaleShorter) + countPairs(femaleTaller, maleShorter);
    }

    // Heights of the entries whose wish matches `taller`.
    private int[] heights(int[] values, boolean taller) {
        int count = 0;
        for (int v : values) if ((v > 0) == taller) count++;
        int[] out = new int[count];
        int k = 0;
        for (int v : values) if ((v > 0) == taller) out[k++] = Math.abs(v);
        return out;
    }

    // Both lists are sorted. p is the shortest one still waiting in small.
    private int countPairs(int[] small, int[] big) {
        int p = 0;
        for (int tall : big) {
            if (p < small.length) {
                int shortest = small[p];
                if (shortest < tall) p++;
            }
        }
        return p;
    }
}
