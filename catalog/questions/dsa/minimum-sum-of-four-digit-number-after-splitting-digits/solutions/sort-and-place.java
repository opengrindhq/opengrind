class Solution {
    public int minimumSum(int num) {
        char[] digits = Integer.toString(num).toCharArray();
        java.util.Arrays.sort(digits);
        // The two smallest digits take the tens places and the two largest take the units places.
        int tens = (digits[0] - '0') + (digits[1] - '0');
        int units = (digits[2] - '0') + (digits[3] - '0');
        return tens * 10 + units;
    }
}
