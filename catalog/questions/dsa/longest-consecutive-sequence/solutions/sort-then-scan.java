import java.util.TreeSet;

class Solution {
    public int longestConsecutive(int[] nums) {
        TreeSet<Integer> ordered = new TreeSet<>(); // every value once, smallest first
        for (int x : nums) {
            ordered.add(x);
        }
        int best = 0;
        int run = 0;
        Integer previous = null;
        for (int value : ordered) {
            if (previous != null && value == previous + 1) {
                run++;
            } else {
                run = 1;
            }
            best = Math.max(best, run);
            previous = value;
        }
        return best;
    }
}
