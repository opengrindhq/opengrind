class Solution {
    public boolean hasTripleSum(TreeNode root, int x) {
        List<Integer> collected = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            collected.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        int n = collected.size();
        int[] values = new int[n];
        for (int i = 0; i < n; i++) values[i] = collected.get(i);
        Arrays.sort(values);
        for (int i = 0; i + 2 < n; i++) {
            int lo = i + 1, hi = n - 1;
            int target = x - values[i];
            while (lo < hi) {
                int s = values[lo] + values[hi];
                if (s == target) return true;
                if (s < target) lo++;
                else hi--;
            }
        }
        return false;
    }
}
