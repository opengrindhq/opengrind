class Solution {
    public int maxMedian(int[] lows, int[] highs, int budget) {
        int n = lows.length;
        int need = (n + 1) / 2;
        long base = 0;
        for (int low : lows) base += low;
        int lo = 1, hi = 0;
        for (int high : highs) hi = Math.max(hi, high);
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (feasible(lows, highs, need, base, budget, mid)) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    private boolean feasible(int[] lows, int[] highs, int need, long base, int budget, int v) {
        List<Integer> eligible = new ArrayList<>();
        for (int i = 0; i < lows.length; i++)
            if (highs[i] >= v) eligible.add(lows[i]);
        if (eligible.size() < need) return false;
        eligible.sort(Collections.reverseOrder());
        long extra = 0;
        for (int i = 0; i < need; i++) extra += Math.max(0, v - eligible.get(i));
        return base + extra <= budget;
    }
}
