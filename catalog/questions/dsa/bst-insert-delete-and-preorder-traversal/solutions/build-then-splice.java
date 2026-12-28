class Solution {
    static class Node {
        int val;
        Node left, right;
        Node(int val) { this.val = val; }
    }

    private Node insert(Node top, int value) {
        Node leaf = new Node(value);
        if (top == null) return leaf;
        Node node = top;
        while (true) {
            if (value < node.val) {
                if (node.left == null) {
                    node.left = leaf;
                    return top;
                }
                node = node.left;
            } else {
                if (node.right == null) {
                    node.right = leaf;
                    return top;
                }
                node = node.right;
            }
        }
    }

    private Node remove(Node root, int target) {
        Node parent = null, cur = root;
        while (cur.val != target) {
            parent = cur;
            cur = target < cur.val ? cur.left : cur.right;
        }

        Node replacement;
        if (cur.left == null || cur.right == null) {
            replacement = cur.left != null ? cur.left : cur.right;
        } else {
            Node above = cur, smallest = cur.right;
            while (smallest.left != null) {
                above = smallest;
                smallest = smallest.left;
            }
            if (above == cur) {
                smallest.left = cur.left; // It keeps its own right side.
            } else {
                above.left = smallest.right;
                smallest.left = cur.left;
                smallest.right = cur.right;
            }
            replacement = smallest;
        }

        if (parent == null) return replacement;
        if (parent.left == cur) parent.left = replacement;
        else parent.right = replacement;
        return root;
    }

    private List<Integer> preorder(Node root) {
        List<Integer> out = new ArrayList<>();
        Deque<Node> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            out.add(node.val);
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
        }
        return out;
    }

    public List<Integer> preorderAfterDelete(int[] values, int target) {
        Node tree = null;
        for (int value : values) {
            tree = insert(tree, value);
        }
        tree = remove(tree, target);
        return preorder(tree);
    }
}
