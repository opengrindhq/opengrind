import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public Node toList(Node root) {
        Node head = null, last = null, node = root;
        Deque<Node> stack = new ArrayDeque<>();
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            Node after = node.right;
            if (last != null) last.right = node;
            else head = node;
            node.left = last;
            last = node;
            node = after;
        }
        return head;
    }
}
