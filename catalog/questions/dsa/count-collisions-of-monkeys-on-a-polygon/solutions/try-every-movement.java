import java.util.*;

class Solution {
    public int monkeyMove(int n) {
        final long MOD = 1000000007L;
        long collisions = 0;
        for (long moves = 0; moves < (1L << n); moves++) {
            // Bit i of moves is 1 when monkey i steps clockwise.
            boolean[] clockwise = new boolean[n];
            int[] ends = new int[n];
            for (int i = 0; i < n; i++) {
                clockwise[i] = ((moves >> i) & 1) == 1;
                ends[i] = clockwise[i] ? (i + 1) % n : (i - 1 + n) % n;
            }
            boolean crossed = false;
            for (int i = 0; i < n; i++) {
                int after = (i + 1) % n;
                if (clockwise[i] && !clockwise[after]) {
                    crossed = true;
                    break;
                }
            }
            Set<Integer> landed = new HashSet<>();
            for (int end : ends) landed.add(end);
            int corners = landed.size();
            if (crossed || corners < n) collisions++;
        }
        return (int) (collisions % MOD);
    }
}
