import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * The prefix tree the suggestions come from.
 *
 * <p>Each node stands for one character, and the path from the root to a node spells a prefix. A node
 * with a count above 0 ends a word, and the count is how many times that word has been searched.
 *
 * <pre>
 * PrefixTree tree = new PrefixTree();
 * tree.put("rain", 12);
 * tree.put("rainbow", 30);
 * tree.wordsUnder("rai");   // [rain 12, rainbow 30], in no particular order
 * </pre>
 */
final class PrefixTree {
    static final class Node {
        final Map<Character, Node> children = new HashMap<>();
        int count;
    }

    private final Node root = new Node();
    private int words;

    /** How many words the tree holds. */
    int size() {
        return words;
    }

    /** Stores word with count as its count. */
    void put(String word, int count) {
        Node node = root;
        for (int i = 0; i < word.length(); i++) {
            node = node.children.computeIfAbsent(word.charAt(i), c -> new Node());
        }
        if (node.count == 0) words++;
        node.count = count;
    }

    /** How many times word has been searched, or 0 for a word the tree doesn't hold. */
    int count(String word) {
        Node node = find(word);
        return node == null ? 0 : node.count;
    }

    /** Forgets word and its count. Longer words through the same nodes stay. */
    void remove(String word) {
        Node parent = find(word.substring(0, word.length() - 1));
        Node node = parent == null ? null : parent.children.get(word.charAt(word.length() - 1));
        if (node == null || node.count == 0) return;
        parent.children.remove(word.charAt(word.length() - 1));
        words--;
    }

    /** Every word that starts with prefix, with its count, in no particular order. */
    List<Match> wordsUnder(String prefix) {
        List<Match> found = new ArrayList<>();
        Node start = find(prefix);
        if (start == null) return found;
        if (start.count > 0) found.add(new Match(prefix, start.count));
        Deque<Node> nodes = new ArrayDeque<>();
        Deque<String> texts = new ArrayDeque<>();
        nodes.push(start);
        texts.push(prefix);
        while (!nodes.isEmpty()) {
            Node node = nodes.pop();
            String text = texts.pop();
            for (Map.Entry<Character, Node> edge : node.children.entrySet()) {
                String word = text + edge.getKey();
                Node child = edge.getValue();
                if (child.count > 0) found.add(new Match(word, child.count));
                nodes.push(child);
                texts.push(word);
            }
        }
        return found;
    }

    /** Every word in the tree with its count, for the nightly export. */
    List<Match> words() {
        return wordsUnder("");
    }

    /** Nodes in the tree, the root included. The support console shows it to watch memory. */
    int nodes() {
        int nodes = 0;
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            nodes++;
            for (Node child : node.children.values()) stack.push(child);
        }
        return nodes;
    }

    /** The node prefix leads to, or null when the tree has no such path. */
    private Node find(String prefix) {
        Node node = root;
        for (int i = 0; i < prefix.length() && node != null; i++) {
            node = node.children.get(prefix.charAt(i));
        }
        return node;
    }
}
