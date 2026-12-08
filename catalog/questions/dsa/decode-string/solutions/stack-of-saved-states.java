import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public String decodeString(String s) {
        Deque<String> outers = new ArrayDeque<>();
        Deque<Integer> counts = new ArrayDeque<>();
        StringBuilder text = new StringBuilder();
        int count = 0;
        for (char ch : s.toCharArray()) {
            if (Character.isDigit(ch)) {
                count = count * 10 + (ch - '0');
            } else if (ch == '[') {
                outers.push(text.toString());
                counts.push(count);
                text = new StringBuilder();
                count = 0;
            } else if (ch == ']') {
                String inner = text.toString();
                int times = counts.pop();
                text = new StringBuilder(outers.pop());
                for (int i = 0; i < times; i++) text.append(inner);
            } else {
                text.append(ch);
            }
        }
        return text.toString();
    }
}
