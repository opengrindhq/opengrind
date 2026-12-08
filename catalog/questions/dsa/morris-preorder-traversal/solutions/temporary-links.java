class Solution {
    public int[] preorderTraversal(TreeNode root) {
        List<Integer> out = new ArrayList<>();
        TreeNode cur = root;
        while (cur != null) {
            if (cur.left == null) {
                out.add(cur.val);
                cur = cur.right;
            } else {
                TreeNode pred = cur.left;
                while (pred.right != null && pred.right != cur) pred = pred.right;
                if (pred.right == null) {
                    out.add(cur.val);
                    pred.right = cur;
                    cur = cur.left;
                } else {
                    pred.right = null;
                    cur = cur.right;
                }
            }
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
