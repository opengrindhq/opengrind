import java.util.ArrayList;
import java.util.List;

class Solution {
    // options.get(i): what value i can become, as {halvings used, subtractions used, the value left}.
    private List<List<int[]>> options;
    private int[] after;
    private int op1, op2;
    private int best;

    public int minArraySum(int[] nums, int k, int op1, int op2) {
        this.op1 = op1;
        this.op2 = op2;
        options = new ArrayList<>();
        for (int x : nums) {
            int half = (x + 1) / 2;
            List<int[]> results = new ArrayList<>();
            results.add(new int[]{0, 0, x});
            results.add(new int[]{1, 0, half});
            int both = Integer.MAX_VALUE;
            if (x >= k) {
                int lower = x - k;
                results.add(new int[]{0, 1, lower});
                both = Math.min(both, (lower + 1) / 2);
            }
            if (half >= k) both = Math.min(both, half - k);
            if (both != Integer.MAX_VALUE) results.add(new int[]{1, 1, both});
            options.add(results);
        }

        best = Integer.MAX_VALUE;
        after = nums.clone();
        choose(0, 0, 0);
        return best;
    }

    private void choose(int i, int a, int b) {
        // Values before i are decided, with a halvings and b subtractions used on them.
        if (i == after.length) {
            int total = 0;
            for (int value : after) total += value;
            best = Math.min(best, total);
            return;
        }
        for (int[] option : options.get(i)) {
            int halvings = option[0], subtractions = option[1], value = option[2];
            if (a + halvings <= op1 && b + subtractions <= op2) {
                after[i] = value;
                choose(i + 1, a + halvings, b + subtractions);
            }
        }
    }
}
