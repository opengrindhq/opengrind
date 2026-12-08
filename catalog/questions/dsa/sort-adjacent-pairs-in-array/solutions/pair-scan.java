class Solution {
    public int[] sortAdjacentPairs(int[] nums) {
        int[] result = nums.clone();
        for (int i = 0; i + 1 < result.length; i += 2) {
            if (result[i] > result[i + 1]) {
                int temp = result[i];
                result[i] = result[i + 1];
                result[i + 1] = temp;
            }
        }
        return result;
    }
}
