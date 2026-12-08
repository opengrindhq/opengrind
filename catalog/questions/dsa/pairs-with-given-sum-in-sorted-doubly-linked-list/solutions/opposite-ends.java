class Solution {
    public List<List<Integer>> pairsWithSum(int[] values, int k) {
        int left = 0, right = values.length - 1;
        List<List<Integer>> result = new ArrayList<>();
        while (left < right) {
            int total = values[left] + values[right];
            if (total == k) {
                result.add(Arrays.asList(values[left], values[right]));
                left++;
                right--;
            } else if (total < k) {
                left++;
            } else {
                right--;
            }
        }
        return result;
    }
}
