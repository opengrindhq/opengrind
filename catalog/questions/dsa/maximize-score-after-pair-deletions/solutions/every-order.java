import java.util.Arrays;

class Solution {
    public int maxScore(int[] nums) {
        int answer = explore(nums, new int[0]);
        return answer;
    }

    // The best final score from here, with `rest` still standing and `taken` already removed.
    private int explore(int[] rest, int[] taken) {
        if (rest.length <= 2) {
            int total = 0;
            for (int x : taken) total += x;
            return total;
        }
        int last = rest.length - 1;
        int[][] moves = {{0, 1}, {last - 1, last}, {0, last}};
        int best = 0;
        for (int move = 0; move < 3; move++) {
            int i = moves[move][0], j = moves[move][1];
            int first = rest[i], second = rest[j];
            int[] kept = new int[rest.length - 2];
            int size = 0;
            for (int k = 0; k <= last; k++) {
                if (k != i && k != j) kept[size++] = rest[k];
            }
            int[] removed = Arrays.copyOf(taken, taken.length + 2);
            removed[taken.length] = first;
            removed[taken.length + 1] = second;
            int reached = explore(kept, removed);
            if (move == 0 || reached > best) best = reached;
        }
        return best;
    }
}
