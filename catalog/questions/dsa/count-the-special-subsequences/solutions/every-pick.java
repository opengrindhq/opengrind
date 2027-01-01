import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countSpecialSubsequences(int[] nums) {
        final int MOD = 1_000_000_007;
        // Each pick is a list of positions. zeros: picks of only 0s; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
        List<List<Integer>> zeros = new ArrayList<>();
        List<List<Integer>> ones = new ArrayList<>();
        List<List<Integer>> twos = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            if (x == 0) {
                List<List<Integer>> longer = take(zeros, i);
                List<List<Integer>> started = List.of(List.of(i));
                zeros.addAll(longer);
                zeros.addAll(started);
            } else if (x == 1) {
                List<List<Integer>> longer = take(ones, i);
                List<List<Integer>> started = take(zeros, i);
                ones.addAll(longer);
                ones.addAll(started);
            } else {
                List<List<Integer>> longer = take(twos, i);
                List<List<Integer>> started = take(ones, i);
                twos.addAll(longer);
                twos.addAll(started);
            }
        }
        return twos.size() % MOD;
    }

    // A copy of every pick, each with position i added at the end.
    private List<List<Integer>> take(List<List<Integer>> picks, int i) {
        List<List<Integer>> taken = new ArrayList<>();
        for (List<Integer> pick : picks) {
            List<Integer> copy = new ArrayList<>(pick);
            copy.add(i);
            taken.add(copy);
        }
        return taken;
    }
}
