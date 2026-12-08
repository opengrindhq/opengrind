class Solution {
    public int minFinalLength(int[] nums) {
        int least = Integer.MAX_VALUE;
        for (int x : nums) least = Math.min(least, x);
        int copies = 0;
        for (int x : nums) {
            // A value that leaves a remainder can keep shrinking the list until one value is left.
            if (x % least != 0) return 1;
            if (x == least) copies++;
        }
        return (copies + 1) / 2;
    }
}
