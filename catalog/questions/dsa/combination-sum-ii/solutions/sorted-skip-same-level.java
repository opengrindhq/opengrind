class Solution {
    public List<List<Integer>> combinationSum2(int[] candidates, int target) {
        Arrays.sort(candidates);
        List<List<Integer>> result = new ArrayList<>();
        walk(candidates, 0, target, new ArrayList<>(), result);
        return result;
    }

    private void walk(int[] candidates, int start, int remaining, List<Integer> chosen, List<List<Integer>> result) {
        if (remaining == 0) {
            result.add(new ArrayList<>(chosen));
            return;
        }
        for (int i = start; i < candidates.length; i++) {
            if (i > start && candidates[i] == candidates[i - 1]) {
                continue;
            }
            if (candidates[i] > remaining) {
                break;
            }
            chosen.add(candidates[i]);
            walk(candidates, i + 1, remaining - candidates[i], chosen, result);
            chosen.remove(chosen.size() - 1);
        }
    }
}
