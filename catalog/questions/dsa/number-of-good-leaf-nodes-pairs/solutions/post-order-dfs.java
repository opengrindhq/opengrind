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
            List<Integer> leaf = new ArrayList<>();
            leaf.add(1);
            return leaf;
        }

        List<Integer> leftDists = dfs(node.left, distance);
        List<Integer> rightDists = dfs(node.right, distance);

        for (int l : leftDists) {
            for (int r : rightDists) {
                if (l + r <= distance) {
                    goodPairs++;
                }
            }
        }

        List<Integer> nextDists = new ArrayList<>();
        for (int d : leftDists) {
            if (d + 1 < distance) {
                nextDists.add(d + 1);
            }
        }
        for (int d : rightDists) {
            if (d + 1 < distance) {
                nextDists.add(d + 1);
            }
        }
        return nextDists;
    }
}
