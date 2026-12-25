class Solution {
    public int minimumOperations(TreeNode root) {
        int total = 0;
        List<TreeNode> below = new ArrayList<>();
        below.add(root);
        while (!below.isEmpty()) {
            List<TreeNode> level = below;
            below = new ArrayList<>();
            int[] values = new int[level.size()];
            for (int i = 0; i < values.length; i++) {
                TreeNode node = level.get(i);
                values[i] = node.val;
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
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
        }
        return total;
    }
}
