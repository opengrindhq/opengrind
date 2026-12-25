class Solution {
    public String smallestFromLeaf(TreeNode root) {
        String best = null;
        // letters.get(d) is the letter of the node at depth d on the path being walked.
        List<Character> letters = new ArrayList<>();
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> depths = new ArrayDeque<>();
        nodes.push(root);
        depths.push(0);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int depth = depths.pop();
            char letter = (char) ('a' + node.val);
            if (depth == letters.size()) {
                letters.add(letter);
            } else {
                letters.set(depth, letter);
            }
            if (node.left == null && node.right == null) {
                StringBuilder word = new StringBuilder();
                for (int d = depth; d >= 0; d--) {
                    word.append(letters.get(d));
                }
                String spelled = word.toString();
                if (best == null || spelled.compareTo(best) < 0) {
                    best = spelled;
                }
            }
            if (node.right != null) {
                nodes.push(node.right);
                depths.push(depth + 1);
            }
            if (node.left != null) {
                nodes.push(node.left);
                depths.push(depth + 1);
            }
        }
        return best;
    }
}
