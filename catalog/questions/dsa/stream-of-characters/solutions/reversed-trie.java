class StreamChecker {
    // A trie over the words read backwards. next[node][c] is -1 when there is no such child.
    private final int[][] next;
    private final boolean[] ends;
    private int nodes = 1;
    private final StringBuilder stream = new StringBuilder();

    public StreamChecker(String[] words) {
        int total = 1;
        for (String w : words) total += w.length();
        next = new int[total][26];
        for (int[] row : next) Arrays.fill(row, -1);
        ends = new boolean[total];
        for (String w : words) {
            int node = 0;
            for (int i = w.length() - 1; i >= 0; i--) {
                int c = w.charAt(i) - 'a';
                if (next[node][c] == -1) next[node][c] = nodes++;
                node = next[node][c];
            }
            ends[node] = true;
        }
    }

    public boolean query(char letter) {
        stream.append(letter);
        int node = 0;
        for (int length = 1; length <= stream.length(); length++) {
            int start = stream.length() - length;
            char ch = stream.charAt(start);  // the newest letter first, then older ones
            int child = next[node][ch - 'a'];
            if (child == -1) return false;  // no word ends with these letters, so no longer ending can match
            node = child;
            if (ends[node]) return true;
        }
        return false;
    }
}
