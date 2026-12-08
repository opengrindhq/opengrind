import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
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
 * <p>Every node also keeps its best words: the first MAX_SUGGESTIONS words under it in the box's order.
 * A suggestion reads them and nothing else. A count that changes updates the best words of the nodes
 * on its word's path only.
 *
 * <pre>
 * PrefixTree tree = new PrefixTree();
 * tree.add("rain", 12);
 * tree.add("rainbow", 30);
 * tree.best("rai", 5);       // [rainbow, rain]
 * </pre>
 */
final class PrefixTree {
    static final class Node {
        final Map<Character, Node> children = new HashMap<>();
        int count;
        List<Match> top = new ArrayList<>(); // the best words under this node, itself included, best first
    }

    private final Node root = new Node();
    private int words;

    /** How many words the tree holds. */
    int size() {
        return words;
    }

    /** Stores word with count as its count. A count of 0 takes the word out. */
    void put(String word, int count) {
        Node[] path = new Node[word.length() + 1];
        Node node = root;
        path[0] = root;
        for (int i = 0; i < word.length(); i++) {
            Node child = node.children.get(word.charAt(i));
            if (child == null) {
                if (count == 0) return;
                child = new Node();
                node.children.put(word.charAt(i), child);
            }
            node = child;
            path[i + 1] = node;
        }
        int old = node.count;
        if (old == count) return;
        if (old == 0) words++;
        else if (count == 0) words--;
        node.count = count;
        Match newKey = new Match(word, count);
        for (int depth = word.length(); depth >= 0; depth--) {
            Node at = path[depth];
            if (count > old) {
                if (!raise(at.top, word, newKey)) break;
            } else if (indexOf(at.top, word) >= 0) {
                at.top = bestOf(at, word.substring(0, depth));
            } else {
                break; // not among this node's best, so not among any node's above it
            }
        }
    }

    /** Adds count to word's count; a new word starts with count. */
    void add(String word, int count) {
        put(word, count(word) + count);
    }

    /** Forgets word and its count. Longer words through the same nodes stay. */
    void remove(String word) {
        put(word, 0);
    }

    /** How many times word has been searched, or 0 for a word the tree doesn't hold. */
    int count(String word) {
        Node node = find(word);
        return node == null ? 0 : node.count;
    }

    /** The first k words that start with prefix, in the box's order. k is at most MAX_SUGGESTIONS. */
    List<String> best(String prefix, int k) {
        List<String> shown = new ArrayList<>();
        Node node = find(prefix);
        if (node == null) return shown;
        for (Match match : node.top) {
            if (shown.size() == k) break;
            shown.add(match.word);
        }
        return shown;
    }

    /** Every word that starts with prefix, with its count, in no particular order. */
    List<Match> wordsUnder(String prefix) {
        List<Match> found = new ArrayList<>();
        Node start = find(prefix);
        if (start == null) return found;
        Deque<Node> nodes = new ArrayDeque<>();
        Deque<String> texts = new ArrayDeque<>();
        nodes.push(start);
        texts.push(prefix);
        while (!nodes.isEmpty()) {
            Node node = nodes.pop();
            String text = texts.pop();
            if (node.count > 0) found.add(new Match(text, node.count));
            for (Map.Entry<Character, Node> edge : node.children.entrySet()) {
                nodes.push(edge.getValue());
                texts.push(text + edge.getKey());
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

    /** Moves a word whose count went up within one node's best words. False when it isn't among them. */
    private static boolean raise(List<Match> top, String word, Match newKey) {
        int at = indexOf(top, word);
        if (at >= 0) {
            top.remove(at);
        } else if (top.size() == Ranking.MAX_SUGGESTIONS
                && Ranking.ORDER.compare(newKey, top.get(top.size() - 1)) >= 0) {
            return false;
        }
        int place = Collections.binarySearch(top, newKey, Ranking.ORDER);
        top.add(place < 0 ? -place - 1 : place, newKey);
        if (top.size() > Ranking.MAX_SUGGESTIONS) top.remove(top.size() - 1);
        return true;
    }

    /** A node's best words worked out again from its own word and its children's best words. */
    private static List<Match> bestOf(Node node, String text) {
        List<Match> keys = new ArrayList<>();
        if (node.count > 0) keys.add(new Match(text, node.count));
        for (Node child : node.children.values()) keys.addAll(child.top);
        keys.sort(Ranking.ORDER);
        return new ArrayList<>(keys.subList(0, Math.min(keys.size(), Ranking.MAX_SUGGESTIONS)));
    }

    private static int indexOf(List<Match> top, String word) {
        for (int i = 0; i < top.size(); i++) {
            if (top.get(i).word.equals(word)) return i;
        }
        return -1;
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
