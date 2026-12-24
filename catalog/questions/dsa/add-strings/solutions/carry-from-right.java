class Solution {
    public String addStrings(String num1, String num2) {
        int i = num1.length() - 1, j = num2.length() - 1, carry = 0;
        StringBuilder digits = new StringBuilder();
        while (i >= 0 || j >= 0 || carry > 0) {
            int x = 0, y = 0;
            if (i >= 0) x = num1.charAt(i--) - '0';
            if (j >= 0) y = num2.charAt(j--) - '0';
            int total = x + y + carry;
            int digit = total % 10;
            carry = total / 10;
            digits.append(digit);
        }
        return digits.reverse().toString();
    }
}
