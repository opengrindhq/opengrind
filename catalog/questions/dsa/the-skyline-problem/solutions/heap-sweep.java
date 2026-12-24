import java.util.*;

class Solution {
    public List<List<Integer>> getSkyline(int[][] buildings) {
        List<long[]> events = new ArrayList<>();  // {x, negated height, right edge}
        for (int[] b : buildings) {
            events.add(new long[] {b[0], -(long) b[2], b[1]});
            events.add(new long[] {b[1], 0, 0});
        }
        events.sort((p, q) -> p[0] != q[0] ? Long.compare(p[0], q[0]) : Long.compare(p[1], q[1]));
        // {negated height, right edge}; the ground is a sentinel that never ends.
        PriorityQueue<long[]> heap = new PriorityQueue<>((p, q) -> Long.compare(p[0], q[0]));
        heap.add(new long[] {0, 1L << 62});
        List<long[]> keys = new ArrayList<>();
        for (long[] e : events) {
            long x = e[0];
            while (heap.peek()[1] <= x) heap.poll();
            if (e[1] != 0) heap.add(new long[] {e[1], e[2]});
            long height = -heap.peek()[0];
            int last = keys.size() - 1;
            if (last >= 0 && keys.get(last)[1] == height) continue;
            // Never two points at one x. In this order the first edge at x already settles the height.
            if (last >= 0 && keys.get(last)[0] == x) {
                keys.get(last)[1] = height;
                if (last > 0 && keys.get(last - 1)[1] == height) keys.remove(last);
            } else {
                keys.add(new long[] {x, height});
            }
        }
        List<List<Integer>> out = new ArrayList<>();
        for (long[] k : keys) out.add(Arrays.asList((int) k[0], (int) k[1]));
        return out;
    }
}
