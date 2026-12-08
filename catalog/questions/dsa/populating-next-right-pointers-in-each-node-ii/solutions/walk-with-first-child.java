class Solution {
    public Node connect(Node root) {
        Node start = root;
        while (start != null) {
            Node first = null, prev = null;
            for (Node node = start; node != null; node = node.next) {
                for (Node child : new Node[] {node.left, node.right}) {
                    if (child == null) continue;
                    if (prev != null) prev.next = child;
                    else first = child;
                    prev = child;
                }
            }
            start = first;
        }
        return root;
    }
}
