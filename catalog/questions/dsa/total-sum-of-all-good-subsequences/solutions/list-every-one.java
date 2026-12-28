import java.util.ArrayList;
import java.util.List;

class Solution {
    public int sumOfGoodSubsequences(int[] nums) {
        final long MOD = 1_000_000_007L;
        List<List<Integer>> good = new ArrayList<>();  // every good subsequence so far
        long answer = 0;
        for (int x : nums) {
            // x can follow only a subsequence whose last number is one away from it.
            List<List<Integer>> made = new ArrayList<>();
            made.add(List.of(x));
            for (List<Integer> seq : good) {
                if (Math.abs(seq.get(seq.size() - 1) - x) == 1) {
                    List<Integer> longer = new ArrayList<>(seq);
                    longer.add(x);
                    made.add(longer);
                }
            }
            long added = 0;
            for (List<Integer> seq : made) {
                for (int value : seq) added += value;
            }
            good.addAll(made);
            answer = (answer + added) % MOD;
        }
        return (int) answer;
    }
}
