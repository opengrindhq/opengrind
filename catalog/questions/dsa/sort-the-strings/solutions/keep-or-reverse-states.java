class Solution {
    public int minReverseCost(String[] words, int[] costs) {
        long INF = 1L << 62;
        int n = words.length;
        String[] flipped = new String[n];
        for (int i = 0; i < n; i++) flipped[i] = new StringBuilder(words[i]).reverse().toString();
        long[] best = {0, costs[0]};
        for (int i = 1; i < n; i++) {
            String[] forms = {words[i], flipped[i]};
            long[] add = {0, costs[i]};
            long[] current = {INF, INF};
            for (int s = 0; s < 2; s++) {
                for (int t = 0; t < 2; t++) {
                    if (best[t] == INF) continue;
                    String prev = t == 0 ? words[i - 1] : flipped[i - 1];
                    if (prev.compareTo(forms[s]) <= 0) current[s] = Math.min(current[s], best[t] + add[s]);
                }
            }
            best = current;
        }
        long result = Math.min(best[0], best[1]);
        return result == INF ? -1 : (int) result;
    }
}
