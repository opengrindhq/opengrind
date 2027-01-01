class Solution {
    public Node buildTree(String s) {
        Deque<Node> stack = new ArrayDeque<>();
        Node root = null;
        int count = 0;
        for (char ch : s.toCharArray()) {
            if (ch == '(') {
                count++;
                Node node = new Node(count, new ArrayList<>());
                if (stack.isEmpty()) {
                    root = node;
                } else {
                    Node parent = stack.peek();
                    parent.children.add(node);
                }
                stack.push(node);
            } else {
                stack.pop(); // The pair that just closed: its node gets no more children.
            }
        }
        return root;
    }
}
