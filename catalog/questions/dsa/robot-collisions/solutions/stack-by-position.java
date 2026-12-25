import java.util.*;

class Solution {
    public int[] survivedRobotsHealths(int[] positions, int[] healths, String directions) {
        int n = positions.length;
        int[] health = healths.clone();
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(positions[a], positions[b]));
        // Indices of right-moving robots still in play; the nearest one is on top.
        Deque<Integer> pending = new ArrayDeque<>();
        for (int i : order) {
            if (directions.charAt(i) == 'R') {
                pending.push(i);
                continue;
            }
            // A left-moving robot meets the nearest right-moving robots first.
            while (!pending.isEmpty() && health[i] > 0) {
                int top = pending.peek();
                int waiting = health[top], arriving = health[i];
                if (waiting < arriving) {
                    pending.pop();
                    health[top] = 0;
                    health[i] = arriving - 1;
                } else if (waiting > arriving) {
                    health[top] = waiting - 1;
                    health[i] = 0;
                } else {
                    pending.pop();
                    health[top] = 0;
                    health[i] = 0;
                }
            }
        }
        int count = 0;
        for (int h : health) {
            if (h > 0) count++;
        }
        int[] result = new int[count];
        int k = 0;
        for (int h : health) {
            if (h > 0) result[k++] = h;
        }
        return result;
    }
}
