import java.util.ArrayDeque;

class Solution {
    public int calculate(String s) {
        long total = 0, number = 0;
        int sign = 1;
        ArrayDeque<long[]> saved = new ArrayDeque<>();  // {total, sign} in front of each group that is still open
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (c >= '0' && c <= '9') {
                number = number * 10 + (c - '0');
            } else if (c == '+' || c == '-') {
                total += sign * number;
                number = 0;
                sign = c == '+' ? 1 : -1;
            } else if (c == '(') {
                saved.push(new long[] {total, sign});
                total = 0;
                sign = 1;
            } else if (c == ')') {
                long group = total + sign * number;
                number = 0;
                long[] outer = saved.pop();
                long before = outer[0], front = outer[1];
                total = before + front * group;
            }
        }
        return (int) (total + sign * number);
    }
}
