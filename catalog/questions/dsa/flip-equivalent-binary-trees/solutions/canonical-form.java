class Solution {
    public boolean flipEquiv(TreeNode root1, TreeNode root2) {
        return form(root1).equals(form(root2));
    }

    // A node's form is its value and the sorted forms of its two children. A missing child has the empty form.
    // Sorting the children removes every flip, so equal forms mean the trees are flip equivalent.
    private String form(TreeNode node) {
        if (node == null) return "";
        String first = form(node.left), second = form(node.right);
        if (second.compareTo(first) < 0) {
            String swap = first;
            first = second;
            second = swap;
        }
        return node.val + "(" + first + "," + second + ")";
    }
}
