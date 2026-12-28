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
                char front = word.charAt(k), back = word.charAt(n - 1 - k);
                int key = front * 256 + back;
                boolean isNew = !node.next.containsKey(key);
                if (isNew) node.next.put(key, new Node());
                node = node.next.get(key);
                // Each earlier word that stops here is both the start and the end of this word.
                long ends = node.ends;
                total += ends;
            }
            node.ends++;
        }
        return total;
    }
}
