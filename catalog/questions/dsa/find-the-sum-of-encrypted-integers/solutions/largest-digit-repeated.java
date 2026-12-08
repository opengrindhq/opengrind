class Solution {
    public int sumOfEncryptedInt(int[] nums) {
        int total = 0;
        for (int x : nums) {
            int largest = 0;
            int count = 0;
            for (int y = x; y > 0; y /= 10) {
                largest = Math.max(largest, y % 10);
                count++;
            }
            int ones = 0;
            for (int i = 0; i < count; i++) {
                ones = ones * 10 + 1;
            }
            total += largest * ones;
        }
        return total;
    }
}
