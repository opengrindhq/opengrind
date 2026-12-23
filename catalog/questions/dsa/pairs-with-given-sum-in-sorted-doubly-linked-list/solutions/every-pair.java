class Solution {
    public List<List<Integer>> pairsWithSum(int[] values, int k) {
        int n = values.length;
        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = values[i] + values[j];
                if (total == k) {
                    result.add(Arrays.asList(values[i], values[j]));
                }
            }
        }
        return result;
    }
}
