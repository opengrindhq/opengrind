import java.util.Arrays;

class Solution {
    public int missingNumber(int[] nums) {
        Arrays.sort(nums); // in place: the values now run up from the smallest
        for (int i = 0; i < nums.length; i++) {
            int v = nums[i];
            if (v != i) { // position i should hold i; it holds more, so i is the hole
                return i;
            }
        }
        return nums.length; // every position held its own number, so n is the one missing
    }
}
