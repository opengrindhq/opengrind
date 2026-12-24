class Solution {
    public TreeNode treeFromString(String s) {
        return build(s);
    }

    // Builds the subtree that text describes.
    private TreeNode build(String text) {
        if (text.isEmpty()) return null;
        int valueEnd = text.length();
        List<String> groups = new ArrayList<>(); // The text inside each outer pair, left side first.
        int depth = 0;
        int start = 0;
        for (int k = 0; k < text.length(); k++) {
            char c = text.charAt(k);
            if (c == '(') {
                if (depth == 0) {
                    if (groups.isEmpty()) valueEnd = k;
                    start = k + 1;
                }
                depth++;
            } else if (c == ')') {
                depth--;
                // Back to depth 0: this parenthesis matches the one that opened the group.
                if (depth == 0) groups.add(text.substring(start, k));
            }
        }
        TreeNode node = new TreeNode(Integer.parseInt(text.substring(0, valueEnd)), null, null);
        for (int g = 0; g < groups.size(); g++) {
            String side = g == 0 ? "left" : "right";
            TreeNode child = build(groups.get(g));
            if (side.equals("left")) node.left = child;
            else node.right = child;
        }
        return node;
    }
}
