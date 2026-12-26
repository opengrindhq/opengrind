class Solution {
    public int[] preorder(Node root) {
        if (root == null) return new int[0];
        int[] result = {root.val};
        for (Node child : root.children) {
            int[] part = preorder(child);
            // A join builds a new array, so everything in result is copied again.
            int[] joined = Arrays.copyOf(result, result.length + part.length);
            System.arraycopy(part, 0, joined, result.length, part.length);
            result = joined;
        }
        return result;
    }
}
