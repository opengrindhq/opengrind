class Solution {
    private static class Node {
        Node[] children = new Node[26];
    }

    public int countDistinctSubstrings(String s) {
        Node root = new Node();
        int count = 0;
        for (int start = 0; start < s.length(); start++) {
            Node node = root;
            for (int i = start; i < s.length(); i++) {
                int ch = s.charAt(i) - 'a';
                Node child = node.children[ch];
                if (child == null) {
                    count++; // a new node is a substring not seen before
                    child = new Node();
                    node.children[ch] = child;
                }
                node = child;
            }
        }
        return count + 1; // the root is the empty substring
    }
}
