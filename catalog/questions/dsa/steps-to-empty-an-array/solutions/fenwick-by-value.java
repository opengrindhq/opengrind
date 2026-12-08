class Solution {
    public long countOperationsToEmptyArray(int[] nums) {
        int n = nums.length;
        int[] tree = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            tree[i] += 1;
            int parent = i + (i & -i);
            if (parent <= n) tree[parent] += tree[i];
        }
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        int front = 0;
        long operations = 0;
        for (int pos : order) {
            long rotations;
            if (pos >= front) {
                rotations = remainingBefore(tree, pos) - remainingBefore(tree, front);
            } else {
                rotations = remainingBefore(tree, n) - remainingBefore(tree, front) + remainingBefore(tree, pos);
            }
            operations += rotations + 1;
            for (int i = pos + 1; i <= n; i += i & -i) tree[i]--;
            front = pos + 1;
        }
        return operations;
    }

    private static long remainingBefore(int[] tree, int i) {
        long total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    }
}
