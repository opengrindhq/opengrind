class Solution {
    public TreeNode treeFromString(String s) {
        TreeNode root = null;
        // The open nodes, and beside each, how many of its child slots are used (an empty pair counts as one).
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> used = new ArrayDeque<>();
        int i = 0, n = s.length();
        while (i < n) {
            char c = s.charAt(i);
            if (c == '(') {
                if (i + 1 < n && s.charAt(i + 1) == ')') {
                    used.push(used.pop() + 1);
                    i += 2;
                } else {
                    i++;
                }
            } else if (c == ')') {
                nodes.pop();
                used.pop();
                i++;
            } else {
                int j = (c == '-') ? i + 1 : i;
                while (j < n && Character.isDigit(s.charAt(j))) j++;
                TreeNode node = new TreeNode(Integer.parseInt(s.substring(i, j)), null, null);
                if (nodes.isEmpty()) {
                    root = node;
                } else {
                    TreeNode parent = nodes.peek();
                    int k = used.pop();
                    if (k == 0) parent.left = node;
                    else parent.right = node;
                    used.push(k + 1);
                }
                nodes.push(node);
                used.push(0);
                i = j;
            }
        }
        return root;
    }
}
