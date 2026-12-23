import java.util.*;

class Solution {
    public List<List<Integer>> combinationSum2(int[] candidates, int target) {
        Arrays.sort(candidates);
        Set<List<Integer>> found = new HashSet<>();
        walk(candidates, 0, target, new ArrayList<>(), found);
        return new ArrayList<>(found);
    }

    private void walk(int[] candidates, int start, int remaining, List<Integer> chosen, Set<List<Integer>> found) {
        if (remaining == 0) {
            found.add(new ArrayList<>(chosen));
            return;
        }
        for (int i = start; i < candidates.length; i++) {
            if (candidates[i] > remaining) {
                break;
            }
            chosen.add(candidates[i]);
            walk(candidates, i + 1, remaining - candidates[i], chosen, found);
            chosen.remove(chosen.size() - 1);
        }
    }
}
