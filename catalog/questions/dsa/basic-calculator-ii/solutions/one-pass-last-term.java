class Solution {
    public int calculate(String s) {
        int total = 0, term = 0, number = 0;
        char op = '+';
        for (char ch : (s + "+").toCharArray()) {
            if (ch == ' ') continue;
            if (Character.isDigit(ch)) {
                number = number * 10 + (ch - '0');
                continue;
            }
            if (op == '+') {
                total += term;
                term = number;
            } else if (op == '-') {
                total += term;
                term = -number;
            } else if (op == '*') {
                term *= number;
            } else {
                term /= number;  // Java integer division truncates toward zero
            }
            op = ch;
            number = 0;
        }
        return total + term;
    }
}
