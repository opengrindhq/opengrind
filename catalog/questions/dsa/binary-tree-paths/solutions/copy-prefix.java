class Solution {
    public List<String> binaryTreePaths(TreeNode root) {
        List<String> paths = new ArrayList<>();
        if (root != null) {
            walk(root, null, paths);
        }
        return paths;
    }

    void walk(TreeNode node, String soFar, List<String> paths) {
        String here = soFar == null ? String.valueOf(node.val) : soFar + "->" + node.val;
        if (node.left == null && node.right == null) {
            paths.add(here);
            return;
        }
        if (node.left != null) walk(node.left, here, paths);
        if (node.right != null) walk(node.right, here, paths);
    }
}
