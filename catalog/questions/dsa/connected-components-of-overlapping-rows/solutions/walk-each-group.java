import java.util.*;

class Solution {
    public int numberOfComponents(int[][] properties, int k) {
        int n = properties.length;
        int[] groupOf = new int[n];  // 0 means no walk has reached the row yet
        int groups = 0;
        for (int start = 0; start < n; start++) {
            if (groupOf[start] != 0) continue;
            groups++;
            groupOf[start] = groups;
            Deque<Integer> waiting = new ArrayDeque<>();
            waiting.add(start);
            while (!waiting.isEmpty()) {
                int row = waiting.remove();
                List<Integer> found = new ArrayList<>();  // the new rows this row leads to
                for (int other = 0; other < n; other++) {
                    if (groupOf[other] != 0) continue;
                    List<Integer> shared = new ArrayList<>();
                    for (int value : properties[row]) {
                        // A repeat of a value already in shared counts once.
                        if (holds(properties[other], value) && !shared.contains(value)) {
                            shared.add(value);
                        }
                    }
                    if (shared.size() >= k) {
                        groupOf[other] = groups;
                        found.add(other);
                    }
                }
                waiting.addAll(found);
            }
        }
        return groups;
    }

    private static boolean holds(int[] row, int value) {
        for (int v : row) {
            if (v == value) return true;
        }
        return false;
    }
}
