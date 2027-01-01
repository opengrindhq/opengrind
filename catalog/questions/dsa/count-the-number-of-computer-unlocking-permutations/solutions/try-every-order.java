import java.util.ArrayList;
import java.util.List;

class Solution {
    private final List<Integer> order = new ArrayList<>(); // unlocked so far, in order
    private long finished = 0;

    public int countUnlockingPermutations(int[] complexity) {
        long MOD = 1000000007L;
        order.clear();
        order.add(0);
        finished = 0;
        unlock(complexity, complexity.length - 1);
        return (int) (finished % MOD);
    }

    private void unlock(int[] complexity, int locked) {
        if (locked == 0) {
            long number = finished + 1; // which finished order this is
            finished = number;
            return;
        }
        for (int i = 1; i < complexity.length; i++) {
            if (order.contains(i)) continue;
            boolean canOpen = false;
            for (int j : order) {
                if (j < i && complexity[j] < complexity[i]) {
                    canOpen = true;
                    break;
                }
            }
            if (canOpen) {
                order.add(i);
                unlock(complexity, locked - 1);
                order.remove(order.size() - 1);
            }
        }
    }
}
