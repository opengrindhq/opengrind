class Solution {
    public int mctFromLeafValues(int[] arr) {
        // The leaves still waiting to be used up, largest at the bottom. The bottom entry is larger than any leaf.
        int[] stack = new int[arr.length + 1];
        int size = 0;
        stack[size++] = Integer.MAX_VALUE;
        int total = 0;
        for (int leaf : arr) {
            while (stack[size - 1] <= leaf) {
                // small is no larger than the leaf on either side of it, so it is used up now.
                int small = stack[--size];
                int partner = Math.min(stack[size - 1], leaf);
                int cost = small * partner;
                total += cost;
            }
            stack[size++] = leaf;
        }
        // What is left falls from bottom to top, so the top one's only neighbour is the one under it.
        while (size > 2) {
            int small = stack[--size];
            int partner = stack[size - 1];
            int cost = small * partner;
            total += cost;
        }
        return total;
    }
}
