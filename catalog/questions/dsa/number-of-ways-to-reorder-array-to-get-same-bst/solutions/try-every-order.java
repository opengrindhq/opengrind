import java.util.Arrays;

class Solution {
    // children[v] = {left child, right child}; 0 means no child.
    private int[][] build(int[] order) {
        int[][] children = new int[order.length + 1][2];
        for (int i = 1; i < order.length; i++) {
            int v = order[i];
            int cur = order[0];
            while (true) {
                int side = v < cur ? 0 : 1;
                if (children[cur][side] == 0) {
                    children[cur][side] = v;
                    break;
                }
                cur = children[cur][side];
            }
        }
        return children;
    }

    // Moves order on to the next one in dictionary order; false after the last.
    private boolean nextOrder(int[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] > order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] < order[i]) j--;
        swap(order, i, j);
        for (int lo = i + 1, hi = order.length - 1; lo < hi; lo++, hi--) swap(order, lo, hi);
        return true;
    }

    private void swap(int[] order, int i, int j) {
        int held = order[i];
        order[i] = order[j];
        order[j] = held;
    }

    public int numOfWays(int[] nums) {
        final long MOD = 1_000_000_007L;
        int[][] target = build(nums);
        int[] order = nums.clone();
        Arrays.sort(order);
        long count = 0;
        do {
            int[][] tree = build(order);
            if (Arrays.deepEquals(tree, target)) count++;
        } while (nextOrder(order));
        return (int) ((count - 1) % MOD); // nums itself is one of the matches
    }
}
