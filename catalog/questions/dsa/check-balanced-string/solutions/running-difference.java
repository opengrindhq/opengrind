class Solution {
    public boolean isBalanced(String num) {
        int difference = 0;
        for (int i = 0; i < num.length(); i++) {
            int digit = num.charAt(i) - '0';
            difference += (i % 2 == 0) ? digit : -digit;
        }
        return difference == 0;
    }
}
