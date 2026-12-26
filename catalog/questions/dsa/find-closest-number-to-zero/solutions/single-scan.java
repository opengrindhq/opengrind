class Solution {
    public int findClosestNumber(int[] nums) {
        int best = nums[0];
        for (int x : nums) {
            int distance = Math.abs(x);
            int smallest = Math.abs(best);
            if (distance < smallest || (distance == smallest && x > best)) best = x;
        }
        return best;
    }
}
