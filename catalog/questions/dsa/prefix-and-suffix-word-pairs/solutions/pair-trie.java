import java.util.HashMap;

class Solution {
    // A trie whose steps are pairs of letters: the front letter and the back letter, packed into one int.
    private static class Node {
        final HashMap<Integer, Node> next = new HashMap<>();
        long ends;  // earlier words that stop at this node
    }

    public long countPrefixSuffixPairs(String[] words) {
        Node root = new Node();
        long total = 0;
        for (String word : words) {
            int n = word.length();
            Node node = root;
            for (int k = 0; k < n; k++) {
                int key = word.charAt(k) * 256 + word.charAt(n - 1 - k);
                node = node.next.computeIfAbsent(key, x -> new Node());
                total += node.ends;
            }
            node.ends++;
        }
        return total;
    }
}
