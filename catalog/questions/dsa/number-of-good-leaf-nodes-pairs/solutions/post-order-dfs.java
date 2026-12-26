import java.util.ArrayList;
import java.util.List;

class Solution {
    private int goodPairs = 0;

    public int countPairs(TreeNode root, int distance) {
        goodPairs = 0;
        dfs(root, distance);
        return goodPairs;
    }

    private List<Integer> dfs(TreeNode node, int distance) {
        if (node == null) {
            return new ArrayList<>();
        }
        if (node.left == null && node.right == null) {
            List<Integer> up = new ArrayList<>();
            up.add(1);
            return up;
        }

        List<Integer> leftDists = dfs(node.left, distance);
        List<Integer> rightDists = dfs(node.right, distance);

        for (int l : leftDists) {
            for (int r : rightDists) {
                // length: the links on the path that joins these two leaves.
                int length = l + r;
                if (length <= distance) {
                    goodPairs++;
                }
            }
        }

        // up: how far the leaves below are from the parent, without those too far to pair again.
        List<Integer> up = new ArrayList<>();
        for (int d : leftDists) {
            if (d + 1 < distance) {
                up.add(d + 1);
            }
        }
        for (int d : rightDists) {
            if (d + 1 < distance) {
                up.add(d + 1);
            }
        }
        return up;
    }
}
