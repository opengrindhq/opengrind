class Solution {
    public int[] countInRange(TreeNode root, int[] lows, int[] highs) {
        // Read the tree smallest value first: left side, node, right side.
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (node != null || !stack.isEmpty()) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode current = stack.pop();
            values.add(current.val);
            node = current.right;
        }

        int[] out = new int[lows.length];
        for (int i = 0; i < lows.length; i++) {
            int low = lows[i], high = highs[i];
            int below = countBelow(values, low);
            int upto = countAtMost(values, high);
            int count = upto - below;
            out[i] = count;
        }
        return out;
    }

    // How many values are below start.
    private int countBelow(List<Integer> values, int start) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int value = values.get(mid);
            if (value < start) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // How many values are at or below end.
    private int countAtMost(List<Integer> values, int end) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int value = values.get(mid);
            if (value <= end) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
