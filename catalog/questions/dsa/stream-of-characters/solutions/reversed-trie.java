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
        for (int i = stream.length() - 1; i >= 0; i--) {
            node = next[node][stream.charAt(i) - 'a'];
            if (node == -1) return false;
            if (ends[node]) return true;
        }
        return false;
    }
}
