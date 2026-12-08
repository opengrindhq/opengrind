class Solution {
    public String addStrings(String num1, String num2) {
        int i = num1.length() - 1, j = num2.length() - 1, carry = 0;
        StringBuilder digits = new StringBuilder();
        while (i >= 0 || j >= 0 || carry > 0) {
            int total = carry;
            if (i >= 0) total += num1.charAt(i--) - '0';
            if (j >= 0) total += num2.charAt(j--) - '0';
            digits.append((char) ('0' + total % 10));
            carry = total / 10;
        }
        return digits.reverse().toString();
    }
}
