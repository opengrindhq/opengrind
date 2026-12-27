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
        Deque<Node> pending = new ArrayDeque<>(); // Finished subtrees that still wait for their condition, the newest on top.
        int n = expression.length();
        for (int i = n - 1; i >= 0; i--) {
            char c = expression.charAt(i);
            if (c == '?' || c == ':') continue;
            Node node = new Node(c);
            if (i + 1 < n && expression.charAt(i + 1) == '?') {
                node.left = pending.pop(); // The true branch was finished last.
                node.right = pending.pop();
            }
            pending.push(node);
        }

        List<String> out = new ArrayList<>();
        List<Node> queue = new ArrayList<>();
        queue.add(pending.peek());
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
}
