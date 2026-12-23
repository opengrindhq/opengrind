class Solution {
    public int[] mergeSort(int[] nums) {
        int[] result = nums.clone();
        for (int i = 1; i < result.length; i++) {
            int value = result[i];
            int j = i - 1;
            while (j >= 0 && result[j] > value) {
                result[j + 1] = result[j];
                j--;
            }
            result[j + 1] = value;
        }
        return result;
    }
}
