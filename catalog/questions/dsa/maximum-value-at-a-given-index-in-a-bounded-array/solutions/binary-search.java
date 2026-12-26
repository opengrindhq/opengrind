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
        long lo = 1;
        long hi = maxSum;
        int ans = 1;
        while (lo <= hi) {
            long mid = lo + (hi - lo) / 2;
            long needed = minSum(mid, n, index);
            if (needed <= maxSum) {
                ans = (int) mid;
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        return ans;
    }
}
