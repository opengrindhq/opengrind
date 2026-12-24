import java.util.Arrays;

class Solution {
    public int wiggleMaxLength(int[] nums) {
        int n = nums.length;
        // The longest zigzag ending at nums[i], with a rise last and with a fall last. Alone, a value is 1.
        int[] up = new int[n];
        int[] down = new int[n];
        Arrays.fill(up, 1);
        Arrays.fill(down, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (nums[i] > nums[j]) {
                    up[i] = Math.max(up[i], down[j] + 1);
                } else if (nums[i] < nums[j]) {
                    down[i] = Math.max(down[i], up[j] + 1);
                }
            }
        }
        return Math.max(Arrays.stream(up).max().getAsInt(), Arrays.stream(down).max().getAsInt());
    }
}
