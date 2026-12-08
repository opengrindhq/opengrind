class Solution {
    public int countValidSelections(int[] nums) {
        long total = 0;
        for (int x : nums) total += x;
        long left = 0;
        int count = 0;
        for (int x : nums) {
            if (x == 0) {
                long right = total - left;
                if (left == right) {
                    count += 2;
                } else if (Math.abs(left - right) == 1) {
                    count += 1;
                }
            }
            left += x;
        }
        return count;
    }
}
