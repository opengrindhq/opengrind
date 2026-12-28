import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean canBalance(String s) {
        String options = "()[]{}";
        List<Integer> spots = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == 'X') spots.add(i);
        }
        long fills = 1;
        for (int i = 0; i < spots.size(); i++) fills *= 6;
        for (long fill = 0; fill < fills; fill++) {
            // Read the fill as a number in base 6: one digit picks the bracket for each X.
            char[] t = s.toCharArray();
            long rest = fill;
            for (int i = spots.size() - 1; i >= 0; i--) {
                t[spots.get(i)] = options.charAt((int) (rest % 6));
                rest /= 6;
            }
            if (balanced(t)) return true;
        }
        return false;
    }

    private boolean balanced(char[] t) {
        char[] stack = new char[t.length];
        int open = 0;
        for (char c : t) {
            if (c == '(' || c == '[' || c == '{') {
                stack[open++] = c;
                continue;
            }
            // A closer must match the last bracket still open.
            if (open == 0) return false;
            char opener = stack[--open];
            char wanted = opener == '(' ? ')' : opener == '[' ? ']' : '}';
            if (wanted != c) return false;
        }
        return open == 0;
    }
}
