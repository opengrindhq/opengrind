class Solution {
    public int[] leafNodes(int[] preorder) {
        List<Integer> leaves = new ArrayList<>();
        for (int i = 0; i + 2 < preorder.length; i++) {
            if (preorder[i] != -1 && preorder[i + 1] == -1 && preorder[i + 2] == -1) {
                leaves.add(preorder[i]);
            }
        }
        int[] result = new int[leaves.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = leaves.get(i);
        }
        return result;
    }
}
