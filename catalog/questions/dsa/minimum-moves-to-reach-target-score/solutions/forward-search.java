import java.util.*;

class Solution {
    public int minMoves(int target, int maxDoubles) {
        // dist.get(used).get(value) is the fewest moves to show value after that many doublings.
        List<Map<Integer, Integer>> dist = new ArrayList<>();
        for (int i = 0; i <= maxDoubles; i++) dist.add(new HashMap<>());
        dist.get(0).put(1, 0);
        Queue<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {1, 0});
        while (!queue.isEmpty()) {
            int[] state = queue.remove();
            int value = state[0], used = state[1];
            int moves = dist.get(used).get(value);
            if (value == target) return moves;
            int added = value + 1;
            long doubled = 2L * value;
            if (added <= target && !dist.get(used).containsKey(added)) {
                dist.get(used).put(added, moves + 1);
                queue.add(new int[] {added, used});
            }
            if (used < maxDoubles && doubled <= target && !dist.get(used + 1).containsKey((int) doubled)) {
                dist.get(used + 1).put((int) doubled, moves + 1);
                queue.add(new int[] {(int) doubled, used + 1});
            }
        }
        return -1;
    }
}
