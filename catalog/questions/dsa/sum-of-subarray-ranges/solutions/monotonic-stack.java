class Solution {
    public long subArrayRanges(int[] nums) {
        // The total is the sum of every piece's largest value minus the sum of every piece's smallest.
        // The smallest values are the largest values of the negated list, with the sign flipped.
        long largest = sumOfLargest(nums);
        int[] negated = new int[nums.length];
        for (int i = 0; i < nums.length; i++) negated[i] = -nums[i];
        return largest + sumOfLargest(negated);
    }

    private long sumOfLargest(int[] values) {
        int n = values.length;
        int[] left = new int[n];
        int[] right = new int[n];
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            int value = values[i];
            while (top > 0 && values[stack[top - 1]] < value) top--;
            int before = top == 0 ? -1 : stack[top - 1];
            int starts = i - before;
            left[i] = starts;
            stack[top++] = i;
        }
        top = 0;
        for (int i = n - 1; i >= 0; i--) {
            int value = values[i];
            // Ties go to the leftmost copy, so each piece is counted once.
            while (top > 0 && values[stack[top - 1]] <= value) top--;
            int after = top == 0 ? n : stack[top - 1];
            int ends = after - i;
            right[i] = ends;
            stack[top++] = i;
        }
        long total = 0;
        for (int i = 0; i < n; i++) {
            long value = values[i];
            long pieces = (long) left[i] * right[i];
            long added = value * pieces;
            total += added;
        }
        return total;
    }
}
