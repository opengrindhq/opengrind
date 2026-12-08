class Solution {
    public int countElements(int[] nums) {
        int lowest = Integer.MAX_VALUE, highest = Integer.MIN_VALUE;
        for (int x : nums) {
            lowest = Math.min(lowest, x);
            highest = Math.max(highest, x);
        }
        int count = 0;
        for (int x : nums) {
            if (x > lowest && x < highest) count++;
        }
        return count;
    }
}
