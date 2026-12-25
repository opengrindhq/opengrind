import java.util.Arrays;

class Solution {
    public int minimumMountainRemovals(int[] nums) {
        int n = nums.length;
        int[] up = new int[n]; // the longest strictly rising run that ends at each position
        Arrays.fill(up, 1);
        for (int end = 0; end < n; end++) {
            for (int j = 0; j < end; j++) {
                if (nums[j] < nums[end]) up[end] = Math.max(up[end], up[j] + 1);
            }
        }
        int[] down = new int[n]; // the longest strictly falling run that starts at each position
        Arrays.fill(down, 1);
        for (int start = n - 1; start >= 0; start--) {
            for (int j = start + 1; j < n; j++) {
                if (nums[j] < nums[start]) down[start] = Math.max(down[start], down[j] + 1);
            }
        }
        int[] kept = new int[n]; // the size of the largest mountain with its top at each position, 0 for none
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            if (up[top] >= 2 && down[top] >= 2) {
                kept[top] = up[top] + down[top] - 1; // the top is counted on both sides
                bestKept = Math.max(bestKept, kept[top]);
            }
        }
        return n - bestKept;
    }
}
