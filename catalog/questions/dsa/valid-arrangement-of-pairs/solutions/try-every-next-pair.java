import java.util.*;

class Solution {
    private int[][] pairs;
    private boolean[] used;
    private List<List<Integer>> arrangement;

    public List<List<Integer>> validArrangement(int[][] pairs) {
        this.pairs = pairs;
        used = new boolean[pairs.length];
        arrangement = new ArrayList<>();
        extend(-1);
        return arrangement;
    }

    // `end` is the number the line ends at. It is not read while the line is empty.
    private boolean extend(int end) {
        if (arrangement.size() == pairs.length) {
            return true;
        }
        for (int i = 0; i < pairs.length; i++) {
            int start = pairs[i][0], finish = pairs[i][1];
            if (used[i] || (!arrangement.isEmpty() && start != end)) {
                continue;
            }
            used[i] = true;
            arrangement.add(Arrays.asList(start, finish));
            if (extend(finish)) {
                return true;
            }
            arrangement.remove(arrangement.size() - 1);
            used[i] = false;
        }
        return false;
    }
}
