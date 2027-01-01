import java.util.ArrayDeque;
import java.util.HashSet;
import java.util.Queue;
import java.util.Set;

class Solution {
    public boolean makeStringsEqual(String s, String target) {
        int n = s.length();
        Set<String> reached = new HashSet<>();
        Queue<String> waiting = new ArrayDeque<>();
        reached.add(s);
        waiting.add(s);
        while (!waiting.isEmpty()) {
            String current = waiting.poll();
            if (current.equals(target)) return true;
            for (int i = 0; i < n; i++) {
                for (int j = 0; j < n; j++) {
                    if (i == j) continue;
                    char[] bits = current.toCharArray();
                    bits[i] = current.charAt(i) == '1' || current.charAt(j) == '1' ? '1' : '0'; // OR
                    bits[j] = current.charAt(i) != current.charAt(j) ? '1' : '0'; // XOR
                    String moved = new String(bits);
                    if (reached.add(moved)) waiting.add(moved);
                }
            }
        }
        return false;
    }
}
