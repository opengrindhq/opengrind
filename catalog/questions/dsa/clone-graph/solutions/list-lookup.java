import java.util.*;

class Solution {
    public Node cloneGraph(Node node) {
        if (node == null) return null;
        List<Node> originals = new ArrayList<>();
        List<Node> copies = new ArrayList<>();
        List<Node> stack = new ArrayList<>();
        stack.add(node);
        while (!stack.isEmpty()) {
            Node current = stack.remove(stack.size() - 1);
            if (indexOf(originals, current) >= 0) continue;
            originals.add(current);
            copies.add(new Node(current.val));
            stack.addAll(current.neighbors);
        }

        for (int i = 0; i < originals.size(); i++) {
            for (Node x : originals.get(i).neighbors) {
                copies.get(i).neighbors.add(copies.get(indexOf(originals, x)));
            }
        }
        return copies.get(0);
    }

    private int indexOf(List<Node> originals, Node target) {
        for (int i = 0; i < originals.size(); i++) {
            if (originals.get(i) == target) return i;
        }
        return -1;
    }
}
