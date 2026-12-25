import java.util.Arrays;

class Solution {
    public int maxProduct(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        return (ordered[n - 1] - 1) * (ordered[n - 2] - 1);
    }
}
