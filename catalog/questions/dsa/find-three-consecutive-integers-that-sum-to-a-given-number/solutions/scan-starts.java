class Solution {
    public long[] sumOfThree(long num) {
        for (long start = -1; start < num; start++) {
            long total = start + (start + 1) + (start + 2);
            if (total == num) return new long[] {start, start + 1, start + 2};
            if (total > num) return new long[0];
        }
        return new long[0];
    }
}
