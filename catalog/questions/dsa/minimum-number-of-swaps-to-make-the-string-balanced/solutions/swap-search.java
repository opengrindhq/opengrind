import java.util.*;

class Solution {
    private record State(String t, int swaps) {}

    public int minSwaps(String s) {
        // Breadth-first search over every string that swaps can reach. The first balanced one found is the fewest swaps.
        Set<String> seen = new HashSet<>();
        seen.add(s);
        Deque<State> queue = new ArrayDeque<>();
        queue.add(new State(s, 0));
        while (!queue.isEmpty()) {
            State state = queue.poll();
            String t = state.t();
            int swaps = state.swaps();
            if (balanced(t)) return swaps;
            for (int i = 0; i < t.length(); i++) {
                for (int j = i + 1; j < t.length(); j++) {
                    if (t.charAt(i) != t.charAt(j)) {
                        char[] chars = t.toCharArray();
                        chars[i] = t.charAt(j);
                        chars[j] = t.charAt(i);
                        String u = new String(chars);
                        if (seen.add(u)) queue.add(new State(u, swaps + 1));
                    }
                }
            }
        }
        return -1;
    }

    private boolean balanced(String t) {
        int depth = 0;
        for (int i = 0; i < t.length(); i++) {
            depth += t.charAt(i) == '[' ? 1 : -1;
            if (depth < 0) return false;
        }
        return depth == 0;
    }
}
