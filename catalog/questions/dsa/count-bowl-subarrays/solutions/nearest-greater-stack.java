class Solution {
    public int countBowlSubarrays(int[] nums) {
        int n = nums.length;
        int[] prevTaller = new int[n];  // -1: no taller wall on the left
        int[] nextTaller = new int[n];  // n: no taller wall on the right
        Arrays.fill(prevTaller, -1);
        Arrays.fill(nextTaller, n);
        findNearestTaller(nums, prevTaller, nextTaller);
        int count = 0;
        for (int m = 0; m < n; m++) {
            int before = prevTaller[m], after = nextTaller[m];
            if (before >= 0 && after < n) count++;
        }
        return count;
    }

    private void findNearestTaller(int[] nums, int[] left, int[] right) {
        int[] stack = new int[nums.length];  // walls still waiting for a taller wall on their right; the shortest is on top
        int top = 0;
        for (int i = 0; i < nums.length; i++) {
            while (top > 0 && nums[stack[top - 1]] < nums[i]) {
                int wall = stack[--top];
                right[wall] = i;
            }
            int before = top > 0 ? stack[top - 1] : -1;
            stack[top++] = i;
            left[i] = before;
        }
    }
}
