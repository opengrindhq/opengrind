class Solution {
    public int maxMedian(int[] lows, int[] highs, int budget) {
        int n = lows.length;
        int need = (n + 1) / 2;
        long base = 0;
        for (int low : lows) base += low;
        int top = 0;
        for (int high : highs) top = Math.max(top, high);
        for (int median = top; median >= 1; median--) {
            List<Integer> reach = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if (highs[i] >= median) reach.add(lows[i]);
            reach.sort(Collections.reverseOrder());
            int count = reach.size();
            int picked = Math.min(need, count);
            long lift = 0;
            for (int i = 0; i < picked; i++) lift += Math.max(0, median - reach.get(i));
            long total = base + lift;
            if (count >= need && total <= budget) return median;
        }
        return 1;
    }
}
