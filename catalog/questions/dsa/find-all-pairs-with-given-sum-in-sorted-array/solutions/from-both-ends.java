class Solution {
    public List<List<Integer>> findPairsWithSum(int[] nums, int target) {
        List<List<Integer>> result = new ArrayList<>();
        int left = 0, right = nums.length - 1;
        while (left < right) {
            int total = nums[left] + nums[right];
            if (total < target) {
                left++;
            } else if (total > target) {
                right--;
            } else if (nums[left] == nums[right]) {
                long count = right - left + 1;
                for (long p = 0; p < count * (count - 1) / 2; p++) result.add(Arrays.asList(nums[left], nums[right]));
                break;
            } else {
                int a = nums[left], b = nums[right];
                int i = left;
                while (nums[i] == a) i++;
                int j = right;
                while (nums[j] == b) j--;
                long pairs = (long) (i - left) * (right - j);
                for (long p = 0; p < pairs; p++) result.add(Arrays.asList(a, b));
                left = i;
                right = j;
            }
        }
        return result;
    }
}
