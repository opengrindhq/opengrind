import java.util.*;

class Solution {
    public int countReachable(String s, int k) {
        final int MOD = 1_000_000_007;
        int n = s.length();
        int windows = n - k + 1;
        // Each string is kept as an integer: string position j is bit n - 1 - j.
        // 64 bits are enough for the short strings this search can finish.
        long start = 0;
        for (char letter : s.toCharArray()) start = start * 2 + (letter - '0');
        long[] masks = new long[windows];
        for (int i = 0; i < windows; i++) masks[i] = ((1L << k) - 1) << (n - k - i);
        Set<Long> seen = new HashSet<>();
        Deque<Long> frontier = new ArrayDeque<>();
        seen.add(start);
        frontier.push(start);
        while (!frontier.isEmpty()) {
            long state = frontier.pop();
            for (long mask : masks) {
                long nxt = state ^ mask;
                if (seen.add(nxt)) frontier.push(nxt);
            }
        }
        return seen.size() % MOD;
    }
}
