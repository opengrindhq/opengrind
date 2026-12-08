class Solution {
    static class BNode {
        int val;
        BNode left, right;
        BNode(int v) { val = v; }
    }

    public List<Integer> preorderAfterDelete(int[] values, int target) {
        BNode root = null;
        for (int v : values) {
            BNode node = new BNode(v);
            if (root == null) {
                root = node;
                continue;
            }
            BNode cur = root;
            while (true) {
                if (v < cur.val) {
                    if (cur.left == null) { cur.left = node; break; }
                    cur = cur.left;
                } else {
                    if (cur.right == null) { cur.right = node; break; }
                    cur = cur.right;
                }
            }
        }
        BNode parent = null, cur = root;
        while (cur.val != target) {
            parent = cur;
            cur = target < cur.val ? cur.left : cur.right;
        }
        BNode replacement;
        if (cur.left == null || cur.right == null) {
            replacement = cur.left != null ? cur.left : cur.right;
        } else {
            BNode up = cur, s = cur.right;
            while (s.left != null) {
                up = s;
                s = s.left;
            }
            if (up == cur) {
                s.left = cur.left;
            } else {
                up.left = s.right;
                s.left = cur.left;
                s.right = cur.right;
            }
            replacement = s;
        }
        if (parent == null) root = replacement;
        else if (parent.left == cur) parent.left = replacement;
        else parent.right = replacement;
        List<Integer> out = new ArrayList<>();
        Deque<BNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            BNode n = stack.pop();
            out.add(n.val);
            if (n.right != null) stack.push(n.right);
            if (n.left != null) stack.push(n.left);
        }
        return out;
    }
}
