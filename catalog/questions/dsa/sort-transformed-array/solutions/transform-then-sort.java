import java.util.Arrays;

class Solution {
    public int[] sortTransformedArray(int[] nums, int a, int b, int c) {
        // Not the optimal answer: the results are sorted from scratch, though the input is already in order.
        int[] results = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int value = a * x * x + b * x + c;
            results[i] = value;
        }
        int[] out = results.clone();
        Arrays.sort(out);
        return out;
    }
}
