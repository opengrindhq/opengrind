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
            } else if (ch == '0') {
                parts.push(new int[]{0, 0, 1});
            } else if (ch == '1') {
                parts.push(new int[]{1, 1, 0});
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
        int[] out = new int[3];
        if (op == '&') {
            out[0] = left[0] & right[0];
            out[1] = Math.min(Math.min(left[1], right[1]), left[1] + right[1] + 1);
            out[2] = Math.min(left[2] + right[2], Math.min(left[2], right[2]) + 1);
        } else {
            out[0] = left[0] | right[0];
            out[1] = Math.min(left[1] + right[1], Math.min(left[1], right[1]) + 1);
            out[2] = Math.min(Math.min(left[2], right[2]), left[2] + right[2] + 1);
        }
        parts.push(out);
    }
}
