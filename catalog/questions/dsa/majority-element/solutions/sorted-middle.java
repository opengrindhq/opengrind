import java.util.Arrays;

class Solution {
    public int majorityElement(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int middle = nums.length / 2;
        return ordered[middle];
    }
}
