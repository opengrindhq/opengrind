import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    private static final int MOD = 1_000_000_007;

    public int waysToReachGoal(String path, int start, int goal, int limit) {
        int width = limit + 1;
        List<Set<String>> lists = emptySets(width); // lists[p]: every distinct move list that ends on spot p
        lists.get(start).add(""); // the empty move list
        for (int i = 0; i < path.length(); i++) {
            char letter = path.charAt(i);
            int step = letter == 'r' ? 1 : -1;
            List<Set<String>> made = emptySets(width);
            for (int p = 0; p < width; p++) {
                int q = p + step;
                if (q < 0 || q >= width) continue; // a list that steps off the line is dropped
                for (String moves : lists.get(p)) made.get(q).add(moves + letter);
            }
            // a set keeps one copy of a list made twice
            for (int p = 0; p < width; p++) lists.get(p).addAll(made.get(p));
        }
        return lists.get(goal).size() % MOD;
    }

    private static List<Set<String>> emptySets(int width) {
        List<Set<String>> sets = new ArrayList<>();
        for (int p = 0; p < width; p++) sets.add(new HashSet<>());
        return sets;
    }
}
