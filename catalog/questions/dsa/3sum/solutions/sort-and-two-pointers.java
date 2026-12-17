class Solution {
    public List<List<Integer>> threeSum(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        List<List<Integer>> answer = new ArrayList<>();
        for (int i = 0; i + 2 < n; i++) {
            boolean repeat = i > 0 && values[i] == values[i - 1];
            if (repeat) { // every set with this value is already found
                continue;
            }
            int left = i + 1, right = n - 1;
            while (left < right) {
                int low = values[left], high = values[right];
                int total = values[i] + low + high;
                if (total < 0) {
                    left++;
                } else if (total > 0) {
                    right--;
                } else {
                    answer.add(Arrays.asList(values[i], low, high));
                    left++;
                    right--;
                    while (left < right && values[left] == values[left - 1]) left++;
                    while (left < right && values[right] == values[right + 1]) right--;
                }
            }
        }
        return answer;
    }
}
