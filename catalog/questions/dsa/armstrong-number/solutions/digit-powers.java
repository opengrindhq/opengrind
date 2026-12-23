class Solution {
    public boolean isArmstrong(int num) {
        String digits = Integer.toString(num);
        int k = digits.length(); // the exponent, the same for every digit
        long total = 0;          // nine digits of 9 add up to more than an int holds
        for (char d : digits.toCharArray()) {
            int digit = d - '0';
            long power = 1;
            for (int i = 0; i < k; i++) {
                power *= digit;
            }
            total += power;
        }
        return total == num;
    }
}
