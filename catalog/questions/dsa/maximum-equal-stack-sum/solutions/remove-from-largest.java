class Solution {
    public int maxEqualSum(int[] stack1, int[] stack2, int[] stack3) {
        int[][] stacks = {stack1, stack2, stack3};
        long[] sums = new long[3];
        int[] tops = new int[3];
        for (int i = 0; i < 3; i++) {
            for (int v : stacks[i]) sums[i] += v;
            tops[i] = stacks[i].length - 1;
        }
        while (sums[0] != sums[1] || sums[1] != sums[2]) {
            int k = 0;
            for (int i = 1; i < 3; i++) if (sums[i] > sums[k]) k = i;
            sums[k] -= stacks[k][tops[k]];
            tops[k]--;
        }
        return (int) sums[0];
    }
}
