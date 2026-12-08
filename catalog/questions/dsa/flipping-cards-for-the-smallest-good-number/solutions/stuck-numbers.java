class Solution {
    public int smallestGoodNumber(int[] fronts, int[] backs) {
        int n = fronts.length;
        // A number printed on both sides of one card faces up whatever we do, so it can never be good.
        Set<Integer> stuck = new HashSet<>();
        for (int i = 0; i < n; i++)
            if (fronts[i] == backs[i]) stuck.add(fronts[i]);

        int best = 0;
        for (int i = 0; i < n; i++)
            for (int v : new int[] {fronts[i], backs[i]})
                if (!stuck.contains(v) && (best == 0 || v < best)) best = v;
        return best;
    }
}
