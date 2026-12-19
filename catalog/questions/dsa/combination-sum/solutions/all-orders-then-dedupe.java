import java.util.*;

class Solution {
    public List<List<Integer>> combinationSum(int[] candidates, int target) {
        Set<List<Integer>> found = new HashSet<>();
        walk(candidates, target, new ArrayList<>(), found);
        return new ArrayList<>(found);
    }

    private void walk(int[] candidates, int remaining, List<Integer> path, Set<List<Integer>> found) {
        if (remaining == 0) {
            // Every order of one combination sorts the same way, so the set keeps it once.
            List<Integer> combo = new ArrayList<>(path);
            Collections.sort(combo);
            found.add(combo);
            return;
        }
        for (int c : candidates) {
            if (c <= remaining) {
                path.add(c);
                walk(candidates, remaining - c, path, found);
                path.remove(path.size() - 1);
            }
        }
    }
}
