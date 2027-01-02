class Solution {
    public int maxEqualSum(int[] stack1, int[] stack2, int[] stack3) {
        int[][] stacks = {stack1, stack2, stack3};
        int[] sums = new int[3];  // at most 10^5 * 10^4 = 10^9, which fits
        int[] tops = new int[3];
        for (int i = 0; i < 3; i++) {
            for (int v : stacks[i]) sums[i] += v;
            tops[i] = stacks[i].length - 1;
        }
        int largest = Math.max(sums[0], Math.max(sums[1], sums[2]));
        int limit = Math.min(sums[0], Math.min(sums[1], sums[2]));
        while (largest > limit) {
            // No shared sum can be above the smallest sum, so the largest stack has to come down.
            int k = 0;
            while (sums[k] != largest) k++;
            int item = stacks[k][tops[k]];
            sums[k] -= item;
            tops[k]--;
            largest = Math.max(sums[0], Math.max(sums[1], sums[2]));
            limit = Math.min(sums[0], Math.min(sums[1], sums[2]));
        }
        return limit;
    }
}
