class Trie {
    private static class Node {
        int pass;  // stored copies that start with the text up to this node
        int end;   // stored copies that end exactly here
        Node[] next = new Node[26];
    }

    private final Node root = new Node();

    private Node find(String text) {
        Node node = root;
        for (int i = 0; i < text.length(); i++) {
            node = node.next[text.charAt(i) - 'a'];
            if (node == null) return null;
        }
        return node;
    }

    public Trie() {
    }

    public void insert(String word) {
        Node node = root;
        for (int i = 0; i < word.length(); i++) {
            int c = word.charAt(i) - 'a';
            if (node.next[c] == null) node.next[c] = new Node();
            node = node.next[c];
            node.pass++;
        }
        node.end++;
    }

    public int countWordsEqualTo(String word) {
        Node node = find(word);
        int ends = node == null ? 0 : node.end;
        return ends;
    }

    public int countWordsStartingWith(String prefix) {
        Node node = find(prefix);
        int passes = node == null ? 0 : node.pass;
        return passes;
    }

    public void erase(String word) {
        Node node = root;
        for (int i = 0; i < word.length(); i++) {
            node = node.next[word.charAt(i) - 'a'];
            node.pass--;
        }
        node.end--;
    }
}
