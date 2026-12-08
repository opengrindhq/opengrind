class Solution {
    public long subArrayRanges(int[] nums) {
        long[] negated = new long[nums.length];
        long[] values = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            values[i] = nums[i];
            negated[i] = -(long) nums[i];
        }
        return sumOfLargest(values) + sumOfLargest(negated);
    }

    private long sumOfLargest(long[] values) {
        int n = values.length;
        long[] left = new long[n];
        long[] right = new long[n];
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && values[stack[top - 1]] < values[i]) top--;
            left[i] = i - (top == 0 ? -1 : stack[top - 1]);
            stack[top++] = i;
        }
        top = 0;
        for (int i = n - 1; i >= 0; i--) {
            while (top > 0 && values[stack[top - 1]] <= values[i]) top--;
            right[i] = (top == 0 ? n : stack[top - 1]) - i;
            stack[top++] = i;
        }
        long total = 0;
        for (int i = 0; i < n; i++) total += values[i] * left[i] * right[i];
        return total;
    }
}
