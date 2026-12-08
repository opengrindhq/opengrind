class Solution {
    public List<List<Integer>> combine(int n, int k) {
        List<List<Integer>> result = new ArrayList<>();
        walk(n, k, 1, new ArrayList<>(), result);
        return result;
    }

    private void walk(int n, int k, int start, List<Integer> current, List<List<Integer>> result) {
        if (current.size() == k) {
            result.add(new ArrayList<>(current));
            return;
        }
        for (int value = start; value <= n - (k - current.size()) + 1; value++) {
            current.add(value);
            walk(n, k, value + 1, current, result);
            current.remove(current.size() - 1);
        }
    }
}
