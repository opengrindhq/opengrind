class Trie {
    private static class TrieNode {
        TrieNode[] next = new TrieNode[26];
        boolean end;  // a stored word ends here
    }

    private final TrieNode root = new TrieNode();

    private TrieNode walk(String text) {
        TrieNode node = root;
        for (int i = 0; i < text.length(); i++) {
            node = node.next[text.charAt(i) - 'a'];
            if (node == null) return null;
        }
        return node;
    }

    public Trie() {
    }

    public void insert(String word) {
        TrieNode node = root;
        for (int i = 0; i < word.length(); i++) {
            int c = word.charAt(i) - 'a';
            if (node.next[c] == null) node.next[c] = new TrieNode();
            node = node.next[c];
        }
        node.end = true;
    }

    public boolean search(String word) {
        TrieNode node = walk(word);
        return node != null && node.end;
    }

    public boolean startsWith(String prefix) {
        TrieNode node = walk(prefix);
        return node != null;
    }
}
