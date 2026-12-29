class Solution {
    public int minFinalLength(int[] nums) {
        int least = Integer.MAX_VALUE;
        for (int x : nums) least = Math.min(least, x);
        int copies = 0;
        for (int x : nums) {
            int left = x % least;
            // A remainder is less than every value here, so it can clear the whole list by itself.
            if (left != 0) return 1;
            if (x == least) copies++;
        }
        // Every value is a multiple of the least one, so only its copies matter: they pair up.
        return (copies + 1) / 2;
    }
}
