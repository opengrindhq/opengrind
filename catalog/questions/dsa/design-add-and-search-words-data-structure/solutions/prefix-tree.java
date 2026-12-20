class WordDictionary {
    private static class Node {
        Node[] next = new Node[26];  // the node after each letter
        boolean end;                 // a stored word ends here
    }

    private final Node root = new Node();

    public WordDictionary() {}

    public void addWord(String word) {
        Node node = root;
        for (char letter : word.toCharArray()) {
            if (node.next[letter - 'a'] == null) node.next[letter - 'a'] = new Node();
            node = node.next[letter - 'a'];
        }
        node.end = true;
    }

    public boolean search(String word) {
        return match(root, word, 0);
    }

    // node is where the first i letters of the query lead.
    private boolean match(Node node, String word, int i) {
        if (i == word.length()) return node.end;  // the query is used up: does a stored word end here?
        char letter = word.charAt(i);
        if (letter == '.') {
            for (int key = 0; key < 26; key++) {  // a dot tries every letter that comes next
                Node child = node.next[key];
                if (child != null && match(child, word, i + 1)) return true;
            }
            return false;
        }
        Node child = node.next[letter - 'a'];
        return child != null && match(child, word, i + 1);
    }
}
