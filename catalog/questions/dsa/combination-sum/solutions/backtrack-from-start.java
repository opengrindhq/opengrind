import java.util.*;

class Solution {
    public List<List<Integer>> combinationSum(int[] candidates, int target) {
        int[] ordered = candidates.clone();
        Arrays.sort(ordered);
        List<List<Integer>> result = new ArrayList<>();
        search(ordered, 0, target, new ArrayList<>(), result);
        return result;
    }

    private void search(int[] ordered, int start, int remaining, List<Integer> path, List<List<Integer>> result) {
        if (remaining == 0) {
            result.add(new ArrayList<>(path));
            return;
        }
        for (int i = start; i < ordered.length; i++) {
            int c = ordered[i];
            if (c > remaining) {
                break;
            }
            path.add(c);
            // Pass i, not i + 1: the same candidate may be picked again, but earlier ones are never revisited.
            search(ordered, i, remaining - c, path, result);
            path.remove(path.size() - 1);
        }
    }
}
