class Solution {
    public int minimizeConcatenatedLength(String[] words) {
        final int INF = Integer.MAX_VALUE / 2;
        // best[a][b]: length of the shortest joined string that starts with letter a and ends with letter b.
        int[][] best = new int[26][26];
        for (int[] row : best) Arrays.fill(row, INF);
        best[words[0].charAt(0) - 'a'][words[0].charAt(words[0].length() - 1) - 'a'] = words[0].length();
        for (int i = 1; i < words.length; i++) {
            String word = words[i];
            int f = word.charAt(0) - 'a', l = word.charAt(word.length() - 1) - 'a', m = word.length();
            int[][] before = best;
            best = new int[26][26];
            for (int[] row : best) Arrays.fill(row, INF);
            for (int first = 0; first < 26; first++) {
                for (int last = 0; last < 26; last++) {
                    int cost = before[first][last];
                    if (cost == INF) continue;

                    // The word goes on the right: the string keeps its first letter and ends with the word's last.
                    int rightShared = last == f ? 1 : 0;
                    int right = cost + m - rightShared;
                    int rightHeld = best[first][l];
                    best[first][l] = Math.min(rightHeld, right);

                    // The word goes on the left: the string starts with the word's first letter and keeps its last.
                    int leftShared = l == first ? 1 : 0;
                    int left = cost + m - leftShared;
                    int leftHeld = best[f][last];
                    best[f][last] = Math.min(leftHeld, left);
                }
            }
        }
        int answer = INF;
        for (int[] row : best)
            for (int length : row) answer = Math.min(answer, length);
        return answer;
    }
}
