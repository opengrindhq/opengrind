class Solution {
    public boolean isBalanced(String num) {
        int difference = 0; // even total minus odd total, so far
        for (int position = 0; position < num.length(); position++) {
            int digit = num.charAt(position) - '0';
            int change = position % 2 == 0 ? digit : -digit;
            difference += change;
        }
        return difference == 0;
    }
}
