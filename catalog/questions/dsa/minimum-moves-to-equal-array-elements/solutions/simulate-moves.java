class Solution {
    public int minMoves(int[] input) {
        int n = input.length;
        long[] nums = new long[n];  // the values can climb past 32 bits on the way
        for (int i = 0; i < n; i++) nums[i] = input[i];
        int moves = 0;
        long lowest = smallest(nums);
        long[] gaps = new long[n];  // how far each element is above the smallest
        for (int i = 0; i < n; i++) gaps[i] = nums[i] - lowest;
        int skip = firstLargest(gaps);
        while (gaps[skip] > 0) {
            for (int i = 0; i < n; i++) {
                if (i != skip) nums[i]++;
            }
            moves++;
            lowest = smallest(nums);
            for (int i = 0; i < n; i++) gaps[i] = nums[i] - lowest;
            skip = firstLargest(gaps);
        }
        return moves;
    }

    private long smallest(long[] values) {
        long best = values[0];
        for (long value : values) best = Math.min(best, value);
        return best;
    }

    private int firstLargest(long[] values) {
        int at = 0;
        for (int i = 1; i < values.length; i++) {
            if (values[i] > values[at]) at = i;
        }
        return at;
    }
}
