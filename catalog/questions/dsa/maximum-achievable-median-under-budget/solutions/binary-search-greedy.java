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
            List<Integer> reach = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if (highs[i] >= mid) reach.add(lows[i]);
            reach.sort(Collections.reverseOrder());
            int count = reach.size();
            int picked = Math.min(need, count);
            long lift = 0;
            for (int i = 0; i < picked; i++) lift += Math.max(0, mid - reach.get(i));
            long total = base + lift;
            if (count >= need && total <= budget) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
