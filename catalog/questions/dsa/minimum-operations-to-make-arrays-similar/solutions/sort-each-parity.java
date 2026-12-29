import java.util.*;

class Solution {
    public long makeSimilar(int[] nums, int[] target) {
        long total = 0;
        for (int parity = 0; parity < 2; parity++) {
            int[] start = keep(nums, parity);
            int[] goal = keep(target, parity);
            Arrays.sort(start);
            Arrays.sort(goal);
            for (int k = 0; k < start.length; k++) {
                int have = start[k];
                int want = goal[k];
                int gap = Math.abs(have - want);
                total += gap;
            }
        }
        return total / 4;
    }

    private static int[] keep(int[] values, int parity) {
        int count = 0;
        for (int v : values) {
            if (v % 2 == parity) count++;
        }
        int[] kept = new int[count];
        int k = 0;
        for (int v : values) {
            if (v % 2 == parity) kept[k++] = v;
        }
        return kept;
    }
}
