class Codec {
    public String serialize(Node root) {
        StringBuilder out = new StringBuilder();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            if (out.length() > 0) out.append(',');
            out.append(node.val).append(':').append(node.children.size());
            // Last child first, so the first child ends up on top.
            for (int i = node.children.size() - 1; i >= 0; i--) stack.push(node.children.get(i));
        }
        return out.toString();
    }

    public Node deserialize(String data) {
        Node rebuilt = null;
        Deque<Node> openNodes = new ArrayDeque<>();
        Deque<Integer> left = new ArrayDeque<>();  // for each open node, its children still to read
        String[] tokens = data.split(",");
        for (String token : tokens) {
            String[] parts = token.split(":");
            int value = Integer.parseInt(parts[0]);
            int count = Integer.parseInt(parts[1]);
            Node node = new Node(value, new ArrayList<>());
            if (openNodes.isEmpty()) {
                rebuilt = node;
            } else {
                openNodes.peek().children.add(node);
                int remaining = left.pop() - 1;
                if (remaining == 0) {
                    openNodes.pop();
                } else {
                    left.push(remaining);
                }
            }
            if (count > 0) {
                openNodes.push(node);
                left.push(count);
            }
        }
        return rebuilt;
    }
}
