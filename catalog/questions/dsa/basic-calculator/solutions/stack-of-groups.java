import java.util.ArrayDeque;

class Solution {
    public int calculate(String s) {
        long result = 0, number = 0;
        int sign = 1;
        ArrayDeque<long[]> saved = new ArrayDeque<>();  // {total, sign} of each group that is still open
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c >= '0' && c <= '9') {
                number = number * 10 + (c - '0');
            } else if (c == '+' || c == '-') {
                result += sign * number;
                number = 0;
                sign = c == '+' ? 1 : -1;
            } else if (c == '(') {
                saved.push(new long[] {result, sign});
                result = 0;
                sign = 1;
            } else if (c == ')') {
                result += sign * number;
                number = 0;
                long[] outer = saved.pop();
                result = outer[0] + outer[1] * result;
            }
        }
        return (int) (result + sign * number);
    }
}
