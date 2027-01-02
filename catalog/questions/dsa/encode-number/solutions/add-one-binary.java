class Solution {
    public String encodeNumber(int num) {
        long rest = (long) num + 1;
        StringBuilder digits = new StringBuilder();
        while (rest > 1) {  // the last 1 left is the leading digit, which the code leaves out
            long digit = rest % 2;
            digits.append(digit);
            rest /= 2;
        }
        return digits.reverse().toString();  // the last digit was found first
    }
}
