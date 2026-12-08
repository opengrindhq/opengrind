class Solution {
    public int remainderByEleven(String number) {
        int remainder = 0;
        for (int i = 0; i < number.length(); i++) {
            remainder = (remainder * 10 + (number.charAt(i) - '0')) % 11;
        }
        return remainder;
    }
}
