class Solution {
    public List<List<Integer>> closestNodes(TreeNode root, int[] queries) {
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
        List<List<Integer>> answer = new ArrayList<>();
        for (int q : queries) {
            int above = firstGreater(values, q);
            int lower = above == 0 ? -1 : values.get(above - 1);
            int atLeast = firstAtLeast(values, q);
            int upper = atLeast == values.size() ? -1 : values.get(atLeast);
            answer.add(Arrays.asList(lower, upper));
        }
        return answer;
    }

    private static int firstGreater(List<Integer> values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values.get(mid) <= q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }

    private static int firstAtLeast(List<Integer> values, int q) {
        int lo = 0, hi = values.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values.get(mid) < q) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
