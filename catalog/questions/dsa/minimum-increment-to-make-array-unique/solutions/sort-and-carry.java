class Solution {
    public int minIncrementForUnique(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        long moves = 0;
        long last = -1;
        for (int x : values) {
            // Take the lowest spot that is at least x and above the spot the previous value took.
            long slot = Math.max(x, last + 1);
            long distance = slot - x;
            moves += distance;
            last = slot;
        }
        return (int) moves;
    }
}
