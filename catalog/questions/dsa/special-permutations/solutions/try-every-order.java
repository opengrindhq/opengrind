class Solution {
    private int[] nums;
    private int[] order;
    private boolean[] placed;
    private long total;

    public int specialPerm(int[] nums) {
        final long MOD = 1_000_000_007L;
        this.nums = nums;
        order = new int[nums.length];
        placed = new boolean[nums.length];
        total = 0;
        place(0);
        return (int) (total % MOD);
    }

    // The first `count` places of the order are filled. Try each number not placed yet in the next one.
    private void place(int count) {
        if (count == nums.length) {
            boolean special = isSpecial();
            if (special) total++;
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            if (placed[i]) continue;
            placed[i] = true;
            order[count] = nums[i];
            place(count + 1);
            placed[i] = false;
        }
    }

    private boolean isSpecial() {
        for (int at = 0; at + 1 < order.length; at++) {
            int a = order[at], b = order[at + 1];
            if (a % b != 0 && b % a != 0) return false;
        }
        return true;
    }
}
