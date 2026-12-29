class Solution {
    private int[] nums;
    private int[] count; // how many numbers each slot holds

    public int maxAndSum(int[] nums, int numSlots) {
        this.nums = nums;
        count = new int[numSlots + 1];
        return place(0, 0);
    }

    // The best final score when the numbers before i are placed and have scored total.
    private int place(int i, int total) {
        if (i == nums.length) return total;
        int x = nums[i];
        int best = -1;
        for (int slot = 1; slot < count.length; slot++) {
            if (count[slot] < 2) {
                int gain = x & slot;
                count[slot] += 1;
                best = Math.max(best, place(i + 1, total + gain));
                count[slot] -= 1;
            }
        }
        return best;
    }
}
