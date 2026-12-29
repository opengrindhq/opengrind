class Solution {
    private final List<Integer> nums = new ArrayList<>();

    public TreeNode insertIntoMaxTree(TreeNode root, int val) {
        nums.clear();
        read(root);
        nums.add(val);
        return build(0, nums.size());
    }

    // Left side, then the node, then right side: the order the values had in the list.
    private void read(TreeNode cur) {
        if (cur == null) return;
        read(cur.left);
        nums.add(cur.val);
        read(cur.right);
    }

    // Build the tree of the piece nums[lo], ..., nums[hi - 1].
    private TreeNode build(int lo, int hi) {
        int size = hi - lo;
        if (size == 0) return null;
        int top = lo;
        for (int i = lo + 1; i < hi; i++) {
            if (nums.get(i) > nums.get(top)) top = i;
        }
        int largest = nums.get(top);
        TreeNode node = new TreeNode(largest, null, null);
        node.left = build(lo, top);
        node.right = build(top + 1, hi);
        return node;
    }
}
