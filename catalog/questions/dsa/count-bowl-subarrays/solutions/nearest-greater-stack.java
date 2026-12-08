class Solution {
    public int countBowlSubarrays(int[] nums) {
        int n = nums.length;
        int[] prevTaller = new int[n];
        int[] nextTaller = new int[n];
        Arrays.fill(nextTaller, n);
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[stack[top - 1]] < nums[i]) {
                nextTaller[stack[--top]] = i;
            }
            prevTaller[i] = top > 0 ? stack[top - 1] : -1;
            stack[top++] = i;
        }
        int count = 0;
        for (int m = 0; m < n; m++) {
            if (prevTaller[m] >= 0 && nextTaller[m] < n) count++;
        }
        return count;
    }
}
