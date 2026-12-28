class Solution {
    public List<List<Integer>> findPairsWithSum(int[] nums, int target) {
        List<List<Integer>> result = new ArrayList<>();
        int left = 0, right = nums.length - 1;
        while (left < right) {
            int low = nums[left], high = nums[right];
            int total = low + high;
            if (total < target) {
                left++;
            } else if (total > target) {
                right--;
            } else if (low == high) {
                // Sorted, so everything from left to right is one value: any two of them pair up.
                long count = right - left + 1;
                long others = count - 1;
                long pairs = count * others / 2;
                for (long p = 0; p < pairs; p++) result.add(Arrays.asList(low, high));
                break;
            } else {
                int i = left;
                while (nums[i] == low) i++;
                int j = right;
                while (nums[j] == high) j--;
                // Every copy of low pairs with every copy of high.
                long lowCount = i - left;
                long highCount = right - j;
                long pairs = lowCount * highCount;
                for (long p = 0; p < pairs; p++) result.add(Arrays.asList(low, high));
                left = i;
                right = j;
            }
        }
        return result;
    }
}
