class Solution {
    public String addBinary(String a, String b) {
        int i = a.length() - 1, j = b.length() - 1, carry = 0;
        StringBuilder digits = new StringBuilder();
        while (i >= 0 || j >= 0 || carry > 0) {
            int x = 0, y = 0;
            if (i >= 0) {
                x = a.charAt(i--) - '0';
            }
            if (j >= 0) {
                y = b.charAt(j--) - '0';
            }
            int total = x + y + carry;
            int digit = total % 2;
            carry = total / 2;
            digits.append(digit);
        }
        return digits.reverse().toString();
    }
}
