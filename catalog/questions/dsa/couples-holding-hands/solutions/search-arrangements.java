import java.util.*;

class Solution {
    public int minSwapsCouples(int[] row) {
        int n = row.length;
        List<Integer> start = new ArrayList<>();
        for (int person : row) start.add(person);
        Map<List<Integer>, Integer> dist = new HashMap<>();
        Queue<List<Integer>> queue = new ArrayDeque<>();
        dist.put(start, 0);
        queue.add(start);
        while (!queue.isEmpty()) {
            List<Integer> state = queue.remove();
            int swaps = dist.get(state);
            // The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
            boolean settled = true;
            for (int seat = 0; seat < n; seat += 2) {
                int partner = state.get(seat) ^ 1;
                if (state.get(seat + 1) != partner) settled = false;
            }
            if (settled) return swaps;
            // Try every swap of two seats from this row.
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    List<Integer> nxt = new ArrayList<>(state);
                    Collections.swap(nxt, i, j);
                    if (!dist.containsKey(nxt)) {
                        dist.put(nxt, swaps + 1);
                        queue.add(nxt);
                    }
                }
            }
        }
        return -1;
    }
}
