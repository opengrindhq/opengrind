class Solution {
    public String removeDigit(String number, char digit) {
        int last = -1;
        for (int i = 0; i < number.length(); i++) {
            if (number.charAt(i) != digit) continue;
            last = i;
            if (i + 1 < number.length() && number.charAt(i + 1) > digit) {
                return number.substring(0, i) + number.substring(i + 1);
            }
        }
        return number.substring(0, last) + number.substring(last + 1);
    }
}
