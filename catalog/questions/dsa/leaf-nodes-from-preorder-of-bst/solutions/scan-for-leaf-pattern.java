class Solution {
    public int[] leafNodes(int[] preorder) {
        List<Integer> leaves = new ArrayList<>();
        for (int i = 0; i + 2 < preorder.length; i++) {
            int value = preorder[i], first = preorder[i + 1], second = preorder[i + 2];
            // A node with -1 in both entries after it has no children.
            if (value != -1 && first == -1 && second == -1) {
                leaves.add(value);
            }
        }
        int[] result = new int[leaves.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = leaves.get(i);
        }
        return result;
    }
}
