class Solution {
    public int[] countInRange(TreeNode root, int[] lows, int[] highs) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (node != null || !stack.isEmpty()) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            values.add(node.val);
            node = node.right;
        }
        int[] out = new int[lows.length];
        for (int i = 0; i < lows.length; i++) {
            out[i] = countAtMost(values, highs[i]) - countBelow(values, lows[i]);
        }
        return out;
    }

    private int countBelow(List<Integer> values, int x) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values.get(mid) < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    private int countAtMost(List<Integer> values, int x) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values.get(mid) <= x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
