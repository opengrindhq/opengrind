import java.util.Arrays;

class Solution {
    public int dominantIndex(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int largest = ordered[n - 1];
        int second = ordered[n - 2];
        int needed = 2 * second;
        if (largest < needed) return -1;
        int index = 0;
        while (nums[index] != largest) index++;
        return index;
    }
}
