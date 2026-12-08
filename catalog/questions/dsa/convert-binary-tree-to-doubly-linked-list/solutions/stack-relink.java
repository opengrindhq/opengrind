class Solution {
    public Node treeToDll(Node root) {
        Node head = null;
        Node prev = null;
        Deque<Node> stack = new ArrayDeque<>();
        Node cur = root;
        while (!stack.isEmpty() || cur != null) {
            while (cur != null) {
                stack.push(cur);
                cur = cur.left;
            }
            cur = stack.pop();
            Node nxt = cur.right;
            cur.left = prev;
            if (prev != null) prev.right = cur;
            else head = cur;
            prev = cur;
            cur = nxt;
        }
        return head;
    }
}
