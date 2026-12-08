class Codec {
    public String serialize(Node root) {
        StringBuilder out = new StringBuilder();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            if (out.length() > 0) out.append(',');
            out.append(node.val).append(':').append(node.children.size());
            for (int i = node.children.size() - 1; i >= 0; i--) stack.push(node.children.get(i));
        }
        return out.toString();
    }

    public Node deserialize(String data) {
        Node root = null;
        Deque<Node> open = new ArrayDeque<>();
        Deque<Integer> left = new ArrayDeque<>();
        for (String token : data.split(",")) {
            String[] parts = token.split(":");
            Node node = new Node(Integer.parseInt(parts[0]), new ArrayList<>());
            int count = Integer.parseInt(parts[1]);
            if (open.isEmpty()) {
                root = node;
            } else {
                open.peek().children.add(node);
                int remaining = left.pop() - 1;
                if (remaining == 0) {
                    open.pop();
                } else {
                    left.push(remaining);
                }
            }
            if (count > 0) {
                open.push(node);
                left.push(count);
            }
        }
        return root;
    }
}
