class Solution {
    public int numOfUnplacedFruits(int[] fruits, int[] baskets) {
        int n = baskets.length;
        int size = 1;
        while (size < n) {
            size *= 2;
        }
        // tree[node] holds the largest free capacity under node. Leaves hold the baskets, and 0 once taken.
        int[] tree = new int[2 * size];
        for (int i = 0; i < n; i++) {
            tree[size + i] = baskets[i];
        }
        for (int node = size - 1; node >= 1; node--) {
            tree[node] = Math.max(tree[2 * node], tree[2 * node + 1]);
        }
        int unplaced = 0;
        for (int fruit : fruits) {
            if (tree[1] < fruit) {
                unplaced++;
                continue;
            }
            // Walk down to the leftmost basket that can hold this fruit type.
            int node = 1;
            while (node < size) {
                node = tree[2 * node] >= fruit ? 2 * node : 2 * node + 1;
            }
            tree[node] = 0;
            for (node /= 2; node >= 1; node /= 2) {
                tree[node] = Math.max(tree[2 * node], tree[2 * node + 1]);
            }
        }
        return unplaced;
    }
}
