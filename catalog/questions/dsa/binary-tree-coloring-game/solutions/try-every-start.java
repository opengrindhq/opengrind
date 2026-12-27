class Solution {
    // The color takes every free node that touches one of its own.
    private void spread(Set<Integer> mine, Set<Integer> theirs, List<List<Integer>> touching) {
        Set<Integer> taken = new HashSet<>();
        for (int here : mine) {
            for (int there : touching.get(here)) {
                if (!theirs.contains(there)) taken.add(there);
            }
        }
        mine.addAll(taken);
    }

    public boolean btreeGameWinningMove(TreeNode root, int n, int x) {
        // A node touches its parent and its children.
        List<List<Integer>> touching = new ArrayList<>();
        for (int value = 0; value <= n; value++) touching.add(new ArrayList<>());
        List<TreeNode> nodes = new ArrayList<>();
        nodes.add(root);
        for (int i = 0; i < nodes.size(); i++) {  // the list grows as we walk it
            TreeNode node = nodes.get(i);
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child == null) continue;
                nodes.add(child);
                touching.get(node.val).add(child.val);
                touching.get(child.val).add(node.val);
            }
        }

        int best = 0;
        for (TreeNode start : nodes) {
            int y = start.val;
            if (y == x) continue;
            // In each round red takes every free node it touches, then blue does the same.
            Set<Integer> red = new HashSet<>(List.of(x));
            Set<Integer> blue = new HashSet<>(List.of(y));
            while (red.size() + blue.size() < n) {
                spread(red, blue, touching);
                spread(blue, red, touching);
            }
            best = Math.max(best, blue.size());
        }
        return best > n - best;
    }
}
