import java.util.*;

class Solution {
    public boolean canTransform(String start, String result) {
        Set<String> seen = new HashSet<>();
        seen.add(start);
        Deque<String> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            String current = queue.poll();
            if (current.equals(result)) return true;
            for (int i = 0; i < current.length() - 1; i++) {
                String pair = current.substring(i, i + 2);
                if (pair.equals("XL") || pair.equals("RX")) {
                    // Swap the two neighbours and remember the new string.
                    String nxt = current.substring(0, i) + pair.charAt(1) + pair.charAt(0) + current.substring(i + 2);
                    if (seen.add(nxt)) queue.add(nxt);
                }
            }
        }
        return false;
    }
}
