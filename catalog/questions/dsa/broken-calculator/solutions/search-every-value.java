import java.util.*;

class Solution {
    public int brokenCalc(int startValue, int target) {
        // No shortest route climbs past twice the larger number, so the search stops there.
        long limit = 2L * Math.max(startValue, target);
        Map<Long, Integer> dist = new HashMap<>();
        dist.put((long) startValue, 0);
        Deque<Long> queue = new ArrayDeque<>();
        queue.add((long) startValue);
        while (!queue.isEmpty()) {
            long value = queue.poll();
            int presses = dist.get(value);
            if (value == target) {
                return presses;
            }
            long doubled = value * 2;
            long lowered = value - 1;
            for (long nxt : new long[] {doubled, lowered}) {
                if (nxt >= 0 && nxt <= limit && !dist.containsKey(nxt)) {
                    dist.put(nxt, presses + 1);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
