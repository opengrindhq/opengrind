import java.util.Arrays;

class Solution {
    public int[] sortedSquares(int[] nums) {
        int[] squares = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int square = nums[i] * nums[i];
            squares[i] = square;
        }
        int[] result = squares.clone();
        Arrays.sort(result);
        return result;
    }
}
