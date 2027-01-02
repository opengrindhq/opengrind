class Solution {
    public int evaluateBinaryExpression(String s) {
        if (s == null) return -1;
        while (s.length() >= 3) {
            int left = s.charAt(0) - '0';
            char op = s.charAt(1);
            int bit = s.charAt(2) - '0';
            int value;
            if (op == 'A') value = left & bit;
            else if (op == 'B') value = left | bit;
            else value = left ^ bit;
            String rest = s.substring(3);
            s = (char) ('0' + value) + rest;
        }
        return s.charAt(0) - '0';
    }
}
