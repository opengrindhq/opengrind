import java.util.Arrays;

class Solution {
    public int findUnsortedSubarray(int[] nums) {
        int n = nums.length;
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int left = 0;
        while (left < n && nums[left] == ordered[left]) left++;
        if (left == n) return 0;
        int right = n - 1;
        while (nums[right] == ordered[right]) right--;
        return right - left + 1;
    }
}
