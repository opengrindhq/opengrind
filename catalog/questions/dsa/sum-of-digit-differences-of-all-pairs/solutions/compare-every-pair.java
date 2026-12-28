class Solution {
    public long sumDigitDifferences(int[] nums) {
        String[] digits = new String[nums.length];
        for (int i = 0; i < nums.length; i++) digits[i] = String.valueOf(nums[i]);
        long total = 0;
        for (int i = 0; i < digits.length; i++) {
            for (int j = i + 1; j < digits.length; j++) {
                String first = digits[i];
                String second = digits[j];
                int distance = 0;
                for (int k = 0; k < first.length(); k++) {
                    if (first.charAt(k) != second.charAt(k)) distance++;
                }
                total += distance;
            }
        }
        return total;
    }
}
