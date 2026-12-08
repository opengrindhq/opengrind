class Solution {
    public String treeToString(TreeNode root) {
        // A String item is plain text to write; a TreeNode item is written out in its place.
        StringBuilder out = new StringBuilder();
        Deque<Object> todo = new ArrayDeque<>();
        todo.push(root);
        while (!todo.isEmpty()) {
            Object item = todo.pop();
            if (item instanceof String) {
                out.append((String) item);
                continue;
            }
            TreeNode node = (TreeNode) item;
            out.append(node.val);
            List<Object> parts = new ArrayList<>();
            if (node.left != null) {
                parts.add("(");
                parts.add(node.left);
                parts.add(")");
            } else if (node.right != null) {
                parts.add("()");
            }
            if (node.right != null) {
                parts.add("(");
                parts.add(node.right);
                parts.add(")");
            }
            for (int i = parts.size() - 1; i >= 0; i--) todo.push(parts.get(i));
        }
        return out.toString();
    }
}
