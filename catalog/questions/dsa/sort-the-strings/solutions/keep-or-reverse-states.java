class Solution {
    public int minReverseCost(String[] words, int[] costs) {
        long INF = 1L << 62;
        int n = words.length;
        String[] flipped = new String[n];
        for (int i = 0; i < n; i++) flipped[i] = new StringBuilder(words[i]).reverse().toString();
        long[] best = {0, costs[0]}; // cheapest totals: this word kept, this word reversed
        for (int i = 1; i < n; i++) {
            String[] before = {words[i - 1], flipped[i - 1]};
            String[] forms = {words[i], flipped[i]};
            long[] adds = {0, costs[i]};
            long[] current = {INF, INF};
            for (int s = 0; s < 2; s++) {
                boolean keptFits = before[0].compareTo(forms[s]) <= 0;
                boolean reversedFits = before[1].compareTo(forms[s]) <= 0;
                long start = Math.min(keptFits ? best[0] : INF, reversedFits ? best[1] : INF);
                long total = start == INF ? INF : start + adds[s];
                current[s] = total;
            }
            best = current;
        }
        long result = Math.min(best[0], best[1]);
        return result == INF ? -1 : (int) result;
    }
}
