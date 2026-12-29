class Solution {
    private int[] nums;
    private int[] perm;
    private boolean[] placed;
    private int bestCost;
    private int[] bestPerm;

    public int[] findPermutation(int[] nums) {
        this.nums = nums;
        perm = new int[nums.length];
        placed = new boolean[nums.length];
        bestCost = -1;
        bestPerm = null;
        place(0);
        return bestPerm;
    }

    // Fill position `i` with each unplaced value, smallest first. The orders then come smallest first too,
    // so replacing the best only on a lower cost keeps the first of equals.
    private void place(int i) {
        int n = nums.length;
        if (i == n) {
            int cost = 0;
            for (int p = 0; p < n; p++) cost += Math.abs(perm[p] - nums[perm[(p + 1) % n]]);
            if (bestCost < 0 || cost < bestCost) {
                bestCost = cost;
                bestPerm = perm.clone();
            }
            return;
        }
        for (int value = 0; value < n; value++) {
            if (placed[value]) continue;
            placed[value] = true;
            perm[i] = value;
            place(i + 1);
            placed[value] = false;
        }
    }
}
