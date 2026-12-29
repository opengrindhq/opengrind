import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int minOperationsToFlip(String expression) {
        // Each finished part: value, cost to make it 0, cost to make it 1.
        Deque<int[]> parts = new ArrayDeque<>();
        Deque<Character> ops = new ArrayDeque<>();
        for (char ch : expression.toCharArray()) {
            if (ch == '(') {
                ops.push(ch);
            } else if (ch == '0' || ch == '1') {
                // A 1 needs one change to be 0 and none to be 1. A 0 is the other way round.
                int digit = ch - '0';
                parts.push(new int[]{digit, digit, 1 - digit});
            } else if (ch == '&' || ch == '|') {
                while (!ops.isEmpty() && (ops.peek() == '&' || ops.peek() == '|')) {
                    combine(parts, ops);
                }
                ops.push(ch);
            } else {
                while (ops.peek() != '(') {
                    combine(parts, ops);
                }
                ops.pop();
            }
        }
        while (!ops.isEmpty()) {
            combine(parts, ops);
        }
        int[] whole = parts.peek();
        return whole[0] == 1 ? whole[1] : whole[2];
    }

    private static void combine(Deque<int[]> parts, Deque<Character> ops) {
        int[] right = parts.pop();
        int[] left = parts.pop();
        char op = ops.pop();
        int value = op == '&' ? (left[0] & right[0]) : (left[0] | right[0]);
        // The operator can end up as & or as |. One of the two is a change.
        int andChange = op == '&' ? 0 : 1;
        int orChange = 1 - andChange;
        // An & is 0 with one side at 0, and 1 with both at 1. An | is the other way round.
        int and0 = Math.min(left[1], right[1]) + andChange;
        int and1 = left[2] + right[2] + andChange;
        int or0 = left[1] + right[1] + orChange;
        int or1 = Math.min(left[2], right[2]) + orChange;
        int[] joined = {value, Math.min(and0, or0), Math.min(and1, or1)};
        parts.push(joined);
    }
}
