import java.util.Arrays;

class Solution {
    public int maxProductDifference(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        return values[n - 1] * values[n - 2] - values[0] * values[1];
    }
}
