class Solution {
    public List<List<Integer>> findTriplets(int[] nums) {
        int[] values = Arrays.stream(nums).distinct().sorted().toArray();
        int n = values.length;
        List<List<Integer>> result = new ArrayList<>();
        for (int k = n - 1; k >= 2; k--) {
            int target = values[k] * values[k];
            int left = 0, right = k - 1;
            while (left < right) {
                int total = values[left] * values[left] + values[right] * values[right];
                if (total == target) {
                    result.add(Arrays.asList(values[left], values[right], values[k]));
                    left++;
                    right--;
                } else if (total < target) {
                    left++;
                } else {
                    right--;
                }
            }
        }
        return result;
    }
}
