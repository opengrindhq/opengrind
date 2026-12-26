import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxPathSumBetweenLeaves(TreeNode root) {
        // paths: for each leaf, its root path, the nodes from the root down to it.
        List<List<TreeNode>> paths = new ArrayList<>();
        walk(root, new ArrayList<>(), paths);
        int best = -1;
        for (int i = 0; i < paths.size(); i++) {
            for (int j = i + 1; j < paths.size(); j++) {
                List<TreeNode> a = paths.get(i);
                List<TreeNode> b = paths.get(j);
                int k = 0;
                while (k < Math.min(a.size(), b.size()) && a.get(k) == b.get(k)) {
                    k++;
                }
                // top: the lowest node both root paths share. It is the highest node on the path between the leaves.
                TreeNode top = a.get(k - 1);
                int total = top.val;
                for (int m = k; m < a.size(); m++) {
                    total += a.get(m).val;
                }
                for (int m = k; m < b.size(); m++) {
                    total += b.get(m).val;
                }
                best = Math.max(best, total);
            }
        }
        return best;
    }

    private void walk(TreeNode node, List<TreeNode> trail, List<List<TreeNode>> paths) {
        trail.add(node);
        if (node.left == null && node.right == null) {
            paths.add(new ArrayList<>(trail));
        } else {
            if (node.left != null) {
                walk(node.left, trail, paths);
            }
            if (node.right != null) {
                walk(node.right, trail, paths);
            }
        }
        trail.remove(trail.size() - 1);
    }
}
