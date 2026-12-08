class Solution {
    public int minimizeConcatenatedLength(String[] words) {
        final int INF = Integer.MAX_VALUE / 2;
        // best[f][l]: the shortest joined string that starts with letter f and ends with letter l.
        int[][] best = new int[26][26];
        for (int[] row : best) Arrays.fill(row, INF);
        best[words[0].charAt(0) - 'a'][words[0].charAt(words[0].length() - 1) - 'a'] = words[0].length();
        for (int i = 1; i < words.length; i++) {
            String w = words[i];
            int f = w.charAt(0) - 'a', l = w.charAt(w.length() - 1) - 'a', m = w.length();
            int[][] next = new int[26][26];
            for (int[] row : next) Arrays.fill(row, INF);
            for (int first = 0; first < 26; first++) {
                for (int last = 0; last < 26; last++) {
                    if (best[first][last] == INF) continue;
                    int cost = best[first][last];
                    // the word goes on the right
                    next[first][l] = Math.min(next[first][l], cost + m - (last == f ? 1 : 0));
                    // the word goes on the left
                    next[f][last] = Math.min(next[f][last], cost + m - (l == first ? 1 : 0));
                }
            }
            best = next;
        }
        int answer = INF;
        for (int[] row : best)
            for (int v : row) answer = Math.min(answer, v);
        return answer;
    }
}
