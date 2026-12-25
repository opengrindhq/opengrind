class Solution {
    public int minimumOperations(TreeNode root) {
        int total = 0;
        List<TreeNode> level = new ArrayList<>();
        level.add(root);
        while (!level.isEmpty()) {
            int[] values = new int[level.size()];
            List<TreeNode> next = new ArrayList<>();
            for (int i = 0; i < values.length; i++) {
                TreeNode node = level.get(i);
                values[i] = node.val;
                if (node.left != null) next.add(node.left);
                if (node.right != null) next.add(node.right);
            }
            int[] target = values.clone();
            Arrays.sort(target);
            for (int i = 0; i < values.length; i++) {
                if (values[i] != target[i]) {
                    int j = i;
                    while (values[j] != target[i]) j++;
                    int moved = values[i];
                    values[i] = values[j];
                    values[j] = moved;
                    total++;
                }
            }
            level = next;
        }
        return total;
    }
}
