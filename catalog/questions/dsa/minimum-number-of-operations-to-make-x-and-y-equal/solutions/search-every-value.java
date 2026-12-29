import java.util.*;

class Solution {
    public int minimumOperationsToMakeEqual(int x, int y) {
        // A multiple of 11 or 5 is never more than 10 steps up, so no best route climbs past this.
        int limit = Math.max(x, y) + 10;
        Map<Integer, Integer> dist = new HashMap<>();
        dist.put(x, 0);
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(x);
        while (!queue.isEmpty()) {
            int value = queue.poll();
            int ops = dist.get(value);
            if (value == y) return ops;
            List<Integer> reached = new ArrayList<>(List.of(value + 1, value - 1));
            if (value % 11 == 0) reached.add(value / 11);
            if (value % 5 == 0) reached.add(value / 5);
            for (int nxt : reached) {
                if (nxt >= 1 && nxt <= limit && !dist.containsKey(nxt)) {
                    dist.put(nxt, ops + 1);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
