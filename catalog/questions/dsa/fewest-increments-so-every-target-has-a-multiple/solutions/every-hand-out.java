class Solution {
    private int[] nums;
    private int[] target;
    private long[] goal; // goal[i]: what nums[i] has to be a multiple of, so far
    private long best;

    public int minimumIncrements(int[] nums, int[] target) {
        this.nums = nums;
        this.target = target;
        goal = new long[nums.length];
        Arrays.fill(goal, 1);
        best = Long.MAX_VALUE;
        place(0, 0);
        return (int) best;
    }

    private void place(int done, long moves) {
        if (done == target.length) {
            best = Math.min(best, moves);
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            long before = goal[i];
            // The smallest number that is a multiple of everything nums[i] has to serve.
            long shared = before / gcd(before, target[done]) * target[done];
            long extra = (shared - value % shared) % shared - (before - value % before) % before;
            long reached = moves + extra;
            goal[i] = shared;
            place(done + 1, reached);
            goal[i] = before;
        }
    }

    private static long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
