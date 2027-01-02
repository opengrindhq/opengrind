class Solution {
    public int sumOfEncryptedInt(int[] nums) {
        int total = 0;
        for (int x : nums) {
            String digits = String.valueOf(x);
            char largest = '0';
            for (char c : digits.toCharArray()) {
                if (c > largest) {
                    largest = c;
                }
            }
            String encrypted = "";
            for (int i = 0; i < digits.length(); i++) {
                encrypted += largest;
            }
            total += Integer.parseInt(encrypted);
        }
        return total;
    }
}
