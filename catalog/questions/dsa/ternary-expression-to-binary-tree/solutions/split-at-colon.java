class Solution {
    private static class Node {
        final char letter;
        Node left;
        Node right;

        Node(char letter) {
            this.letter = letter;
        }
    }

    public List<String> ternaryTree(String expression) {
        List<String> out = new ArrayList<>();
        List<Node> queue = new ArrayList<>();
        queue.add(build(expression));
        int head = 0;
        while (head < queue.size()) {
            Node node = queue.get(head);
            head++;
            if (node == null) {
                out.add("#");
                continue;
            }
            out.add(String.valueOf(node.letter));
            queue.add(node.left);
            queue.add(node.right);
        }
        while (!out.isEmpty() && out.get(out.size() - 1).equals("#")) out.remove(out.size() - 1);
        return out;
    }

    // The colon that belongs to the first question mark of text.
    private int matchingColon(String text) {
        int unmatched = 0; // Question marks read so far whose colon has not come yet.
        for (int k = 1; k < text.length(); k++) {
            if (text.charAt(k) == '?') {
                unmatched++;
            } else if (text.charAt(k) == ':') {
                unmatched--;
                if (unmatched == 0) return k;
            }
        }
        return -1;
    }

    // Builds the subtree that text describes.
    private Node build(String text) {
        Node node = new Node(text.charAt(0));
        if (text.length() > 1) {
            int colon = matchingColon(text);
            node.left = build(text.substring(2, colon));
            node.right = build(text.substring(colon + 1));
        }
        return node;
    }
}
