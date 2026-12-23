import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int calculate(String s) {
        Deque<Integer> terms = new ArrayDeque<>();
        int number = 0;
        char op = '+';
        for (char ch : (s + "+").toCharArray()) {
            if (ch == ' ') continue;
            if (Character.isDigit(ch)) {
                number = number * 10 + (ch - '0');
                continue;
            }
            if (op == '+') {
                terms.push(number);
            } else if (op == '-') {
                terms.push(-number);
            } else if (op == '*') {
                terms.push(terms.pop() * number);
            } else {
                terms.push(terms.pop() / number);  // Java integer division truncates toward zero
            }
            op = ch;
            number = 0;
        }
        int total = 0;
        for (int term : terms) total += term;
        return total;
    }
}
