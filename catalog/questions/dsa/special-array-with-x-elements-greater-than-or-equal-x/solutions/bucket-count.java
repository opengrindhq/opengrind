class Solution {
    public int specialArray(int[] nums) {
        int n = nums.length;
        // Tally each value, folding anything above n into the last slot.
        int[] bucket = new int[n + 1];
        for (int v : nums) bucket[Math.min(v, n)]++;
        int atLeast = 0;
        // Walk x down from n, keeping a running count of values at least x.
        for (int x = n; x >= 0; x--) {
            atLeast += bucket[x];
            if (atLeast == x) return x;
        }
        return -1;
    }
}
