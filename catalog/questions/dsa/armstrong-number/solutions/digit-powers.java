class Solution {
    public boolean isArmstrong(int num) {
        String digits = Integer.toString(num);
        int k = digits.length();
        long total = 0;
        for (int i = 0; i < k; i++) {
            long power = 1;
            for (int j = 0; j < k; j++) {
                power *= digits.charAt(i) - '0';
            }
            total += power;
        }
        return total == num;
    }
}
