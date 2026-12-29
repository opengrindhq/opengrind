class Solution {
    public int minElements(int[] nums, int limit, int goal) {
        long total = 0;
        for (int x : nums) total += x;
        int count = 0;
        while (total != goal) {
            long missing = goal - total;
            // Append what is missing, or as much of it as the limit allows.
            long value = Math.max(-limit, Math.min(limit, missing));
            total += value;
            count++;
        }
        return count;
    }
}
