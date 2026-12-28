class Solution {
    public List<List<Integer>> closestNodes(TreeNode root, int[] queries) {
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

        List<List<Integer>> answer = new ArrayList<>();
        for (int q : queries) {
            int count = countAtMost(values, q);
            int lower = count > 0 ? values.get(count - 1) : -1;
            int first = firstAtLeast(values, q);
            int upper = first < values.size() ? values.get(first) : -1;
            answer.add(Arrays.asList(lower, upper));
        }
        return answer;
    }

    // How many values are at most q.
    private static int countAtMost(List<Integer> values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int value = values.get(mid);
            if (value <= q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    // Position of the first value that is at least q.
    private static int firstAtLeast(List<Integer> values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int value = values.get(mid);
            if (value < q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
