class Solution {
    public int[] flipMatchVoyage(TreeNode root, int[] voyage) {
        List<Integer> flips = new ArrayList<>();
        int[] position = {0};
        if (!walk(root, voyage, position, flips)) return new int[] {-1};
        return flips.stream().mapToInt(Integer::intValue).toArray();
    }

    private boolean walk(TreeNode node, int[] voyage, int[] position, List<Integer> flips) {
        if (node == null) return true;
        // The walk must reach this node at the next place in the voyage.
        if (node.val != voyage[position[0]]) return false;
        position[0]++;
        // Only a present left child that is not next forces a flip.
        if (node.left != null && node.left.val != voyage[position[0]]) {
            flips.add(node.val);
            TreeNode swapped = node.left;
            node.left = node.right;
            node.right = swapped;
        }
        return walk(node.left, voyage, position, flips) && walk(node.right, voyage, position, flips);
    }
}
