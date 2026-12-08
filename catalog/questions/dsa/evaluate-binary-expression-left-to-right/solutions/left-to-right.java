class Solution {
    public int evaluateBinaryExpression(String s) {
        if (s == null) return -1;
        int result = s.charAt(0) - '0';
        for (int i = 1; i + 1 < s.length(); i += 2) {
            int bit = s.charAt(i + 1) - '0';
            char op = s.charAt(i);
            if (op == 'A') result &= bit;
            else if (op == 'B') result |= bit;
            else result ^= bit;
        }
        return result;
    }
}
