import java.util.*;

class Solution {
    public int distinctIntegers(int n) {
        Set<Integer> board = new HashSet<>();
        Deque<Integer> pending = new ArrayDeque<>();
        board.add(n);
        pending.push(n);
        while (!pending.isEmpty()) {
            int x = pending.pop();
            int[] remainders = new int[n];
            for (int i = 1; i <= n; i++) remainders[i - 1] = x % i;
            List<Integer> added = new ArrayList<>();
            for (int i = 1; i <= n; i++) {
                if (remainders[i - 1] == 1 && !board.contains(i)) added.add(i);
            }
            for (int i : added) {
                board.add(i);
                pending.push(i);
            }
        }
        return board.size();
    }
}
