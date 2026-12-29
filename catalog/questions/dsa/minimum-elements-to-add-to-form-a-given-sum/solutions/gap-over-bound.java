class Solution {
    public int minElements(int[] nums, int limit, int goal) {
        long total = 0;
        for (int x : nums) total += x;
        long gap = Math.abs(goal - total);
        // Dividing counts only full steps of `limit`. The spare fills up a last step that is only partly used.
        long spare = limit - 1;
        long padded = gap + spare;
        long count = padded / limit;
        return (int) count;
    }
}
