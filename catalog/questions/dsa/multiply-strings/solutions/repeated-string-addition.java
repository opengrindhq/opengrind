class Solution {
    private String addStrings(String a, String b) {
        int i = a.length() - 1;
        int j = b.length() - 1;
        int carry = 0;
        StringBuilder out = new StringBuilder();
        while (i >= 0 || j >= 0 || carry > 0) {
            int x = i >= 0 ? a.charAt(i) - '0' : 0;
            int y = j >= 0 ? b.charAt(j) - '0' : 0;
            int sum = x + y + carry;
            carry = sum / 10;
            out.append((char) ('0' + sum % 10));
            i--;
            j--;
        }
        return out.reverse().toString();
    }

    public String multiply(String num1, String num2) {
        String total = "0";
        int m = num2.length();
        for (int place = 0; place < m; place++) {
            int digit = num2.charAt(m - 1 - place) - '0';
            String partial = "0";
            for (int copy = 1; copy <= digit; copy++) {
                partial = addStrings(partial, num1);
            }
            // A digit one place further left is worth ten times more: one more zero.
            String shifted = partial + "0".repeat(place);
            total = addStrings(total, shifted);
        }
        int start = 0;
        while (start < total.length() - 1 && total.charAt(start) == '0') {
            start++;
        }
        return total.substring(start);
    }
}
