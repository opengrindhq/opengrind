class Solution {
    // The smallest total with v at index.
    private long minSum(long v, int n, int index) {
        long total = v;
        long leftCount = index;
        if (v - 1 >= leftCount) {
            total += (v - 1 + v - leftCount) * leftCount / 2;
        } else {
            long ones = leftCount - (v - 1);
            total += v * (v - 1) / 2 + ones;
        }

        long rightCount = n - 1 - index;
        if (v - 1 >= rightCount) {
            total += (v - 1 + v - rightCount) * rightCount / 2;
        } else {
            long ones = rightCount - (v - 1);
            total += v * (v - 1) / 2 + ones;
        }
        return total;
    }

    public int maxValue(int n, int index, int maxSum) {
        long v = 1;
        while (true) {
            long tried = v + 1;
            long needed = minSum(tried, n, index);
            if (needed > maxSum) break;
            v = tried;
        }
        return (int) v;
    }
}
