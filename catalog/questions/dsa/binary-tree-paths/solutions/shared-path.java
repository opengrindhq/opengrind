class Solution {
    public List<String> binaryTreePaths(TreeNode root) {
        List<String> paths = new ArrayList<>();
        List<String> values = new ArrayList<>();
        if (root != null) {
            walk(root, values, paths);
        }
        return paths;
    }

    void walk(TreeNode node, List<String> values, List<String> paths) {
        values.add(String.valueOf(node.val));
        if (node.left == null && node.right == null) {
            paths.add(String.join("->", values));
        } else {
            if (node.left != null) walk(node.left, values, paths);
            if (node.right != null) walk(node.right, values, paths);
        }
        values.remove(values.size() - 1);
    }
}
