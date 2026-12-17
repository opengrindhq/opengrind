class Solution {
    // A trie node: the child for each letter, and the word that ends here (null if none).
    private static class Node {
        Node[] next = new Node[26];
        String word;
    }

    public List<String> findWords(char[][] board, String[] words) {
        Node root = new Node();
        for (String w : words) {
            Node node = root;
            for (char ch : w.toCharArray()) {
                int k = ch - 'a';
                if (node.next[k] == null) node.next[k] = new Node();
                node = node.next[k];
            }
            node.word = w;
        }
        List<String> found = new ArrayList<>();
        for (int r = 0; r < board.length; r++) {
            for (int c = 0; c < board[0].length; c++) {
                dfs(board, r, c, root, found);
            }
        }
        return found;
    }

    private void dfs(char[][] board, int r, int c, Node parent, List<String> found) {
        char letter = board[r][c];
        if (letter == '#') return;  // already on the current path
        Node child = parent.next[letter - 'a'];
        if (child == null) return;
        if (child.word != null) {
            found.add(child.word);  // taken out once found
            child.word = null;
        }
        board[r][c] = '#';
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < board.length && nc >= 0 && nc < board[0].length) {
                dfs(board, nr, nc, child, found);
            }
        }
        board[r][c] = letter;
    }
}
