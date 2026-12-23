class Solution {
    public List<List<Integer>> pairsWithSum(int[] values, int k) {
        int left = 0, right = values.length - 1;
        List<List<Integer>> result = new ArrayList<>();
        while (left < right) {
            int low = values[left];
            int high = values[right];
            int total = low + high;
            if (total == k) {
                result.add(Arrays.asList(low, high));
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
