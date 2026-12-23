class Solution {
    public long countOperationsToEmptyArray(int[] nums) {
        int n = nums.length;
        int[] tree = buildTree(n);
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        int front = 0; // the spot the front has reached, counted in the original array
        long operations = 0;
        for (int pos : order) {
            long beforeFront = remainingBefore(tree, front);
            long beforePos = remainingBefore(tree, pos);
            long rotations;
            if (pos >= front) {
                rotations = beforePos - beforeFront;
            } else {
                long remaining = remainingBefore(tree, n);
                rotations = remaining - beforeFront + beforePos;
            }
            operations += rotations + 1;
            removeAt(tree, pos);
            front = pos + 1;
        }
        return operations;
    }

    // tree[i] (1-based) counts the numbers left in block i: the last `size` of the first i spots.
    private static int[] buildTree(int n) {
        int[] tree = new int[n + 1];
        for (int i = 1; i <= n; i++) {
            tree[i] += 1;
            int size = i & -i;
            int parent = i + size;
            if (parent <= n) tree[parent] += tree[i];
        }
        return tree;
    }

    // Numbers still present among the first i spots.
    private static long remainingBefore(int[] tree, int i) {
        long total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    }

    private static void removeAt(int[] tree, int pos) {
        for (int i = pos + 1; i < tree.length; i += i & -i) tree[i]--;
    }
}
