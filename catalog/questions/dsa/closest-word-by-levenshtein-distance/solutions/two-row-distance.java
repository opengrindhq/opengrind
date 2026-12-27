class Solution {
    public String closestWord(String query, String[] words) {
        String best = null;
        int bestDist = -1;
        for (String w : words) {
            int dist = editDistance(query, w);
            if (best == null || dist < bestDist || (dist == bestDist && w.compareTo(best) < 0)) {
                best = w;
                bestDist = dist;
            }
        }
        return best;
    }

    // The fewest edits that turn a into b. Row i is for the first i letters of a, column j for the first j of b.
    private int editDistance(String a, String b) {
        int[] prev = new int[b.length() + 1];
        int[] cur = new int[b.length() + 1];
        for (int j = 0; j <= b.length(); j++) prev[j] = j; // an empty start of a: insert every letter
        for (int i = 1; i <= a.length(); i++) {
            char x = a.charAt(i - 1);
            cur[0] = i; // an empty start of b: delete every letter
            for (int j = 1; j <= b.length(); j++) {
                char y = b.charAt(j - 1);
                int corner = prev[j - 1];
                // Delete x (above), insert y (left), or replace x with y (corner), which is free when they match.
                int fewest = Math.min(Math.min(prev[j] + 1, cur[j - 1] + 1), corner + (x != y ? 1 : 0));
                cur[j] = fewest;
            }
            int[] t = prev;
            prev = cur;
            cur = t;
        }
        return prev[b.length()];
    }
}
