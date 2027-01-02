class Solution {
    public int sumOfEncryptedInt(int[] nums) {
        int total = 0;
        for (int x : nums) {
            int largest = 0;
            int ones = 0;
            int rest = x;
            while (rest > 0) {
                int digit = rest % 10;
                rest /= 10;
                largest = Math.max(largest, digit);
                ones = ones * 10 + 1;
            }
            int encrypted = largest * ones;
            total += encrypted;
        }
        return total;
    }
}
