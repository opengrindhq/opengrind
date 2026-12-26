import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minimumLength(String s) {
        StringBuilder chars = new StringBuilder(s);
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < chars.length(); i++) {
                char c = chars.charAt(i);
                List<Integer> left = new ArrayList<>();
                List<Integer> right = new ArrayList<>();
                for (int j = 0; j < i; j++) {
                    if (chars.charAt(j) == c) left.add(j);
                }
                for (int j = i + 1; j < chars.length(); j++) {
                    if (chars.charAt(j) == c) right.add(j);
                }
                if (!left.isEmpty() && !right.isEmpty()) {
                    int a = left.get(left.size() - 1), b = right.get(0);
                    // Delete the right copy first, so the left index is still valid.
                    chars.deleteCharAt(b);
                    chars.deleteCharAt(a);
                    changed = true;
                    break;
                }
            }
        }
        return chars.length();
    }
}
