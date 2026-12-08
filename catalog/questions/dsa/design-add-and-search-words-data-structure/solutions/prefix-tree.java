class WordDictionary {
    private static class Node {
        Node[] next = new Node[26];
        boolean end;
    }

    private final Node root = new Node();

    public WordDictionary() {}

    public void addWord(String word) {
        Node node = root;
        for (char c : word.toCharArray()) {
            if (node.next[c - 'a'] == null) node.next[c - 'a'] = new Node();
            node = node.next[c - 'a'];
        }
        node.end = true;
    }

    public boolean search(String word) {
        return matchFrom(root, word, 0);
    }

    private boolean matchFrom(Node node, String word, int i) {
        if (i == word.length()) return node.end;
        char c = word.charAt(i);
        if (c == '.') {
            for (Node child : node.next) {
                if (child != null && matchFrom(child, word, i + 1)) return true;
            }
            return false;
        }
        Node child = node.next[c - 'a'];
        return child != null && matchFrom(child, word, i + 1);
    }
}
