class Solution {
    public List<List<Integer>> combinationSum3(int k, int n) {
        List<List<Integer>> result = new ArrayList<>();
        extend(k, n, 1, new ArrayList<>(), result);
        return result;
    }

    private void extend(int k, int remaining, int start, List<Integer> chosen, List<List<Integer>> result) {
        if (chosen.size() == k) {
            if (remaining == 0) {
                result.add(new ArrayList<>(chosen));
            }
            return;
        }
        for (int digit = start; digit <= 9 && digit <= remaining; digit++) {
            chosen.add(digit);
            extend(k, remaining - digit, digit + 1, chosen, result);
            chosen.remove(chosen.size() - 1);
        }
    }
}
