class Solution {
    public String closestWord(String query, String[] words) {
        String best = null;
        int bestDist = -1;
        for (String w : words) {
            int d = editDistance(query, w);
            if (best == null || d < bestDist || (d == bestDist && w.compareTo(best) < 0)) {
                best = w;
                bestDist = d;
            }
        }
        return best;
    }

    private int editDistance(String a, String b) {
        int[] prev = new int[b.length() + 1];
        int[] cur = new int[b.length() + 1];
        for (int j = 0; j <= b.length(); j++) prev[j] = j;
        for (int i = 1; i <= a.length(); i++) {
            cur[0] = i;
            for (int j = 1; j <= b.length(); j++) {
                int subst = prev[j - 1] + (a.charAt(i - 1) != b.charAt(j - 1) ? 1 : 0);
                cur[j] = Math.min(Math.min(prev[j] + 1, cur[j - 1] + 1), subst);
            }
            int[] t = prev;
            prev = cur;
            cur = t;
        }
        return prev[b.length()];
    }
}
