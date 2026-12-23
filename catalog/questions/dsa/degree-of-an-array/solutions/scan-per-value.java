class Solution {
    public int findShortestSubArray(int[] nums) {
        Set<Integer> values = new HashSet<>();
        for (int x : nums) values.add(x);
        int top = 0;
        for (int x : values) top = Math.max(top, countOf(nums, x));
        int best = nums.length;
        for (int value : values) {
            int copies = countOf(nums, value);
            if (copies == top) {
                int first = 0;
                while (nums[first] != value) first++;
                int last = nums.length - 1;
                while (nums[last] != value) last--;
                int length = last - first + 1;
                best = Math.min(best, length);
            }
        }
        return best;
    }

    private int countOf(int[] nums, int x) {
        int count = 0;
        for (int num : nums) {
            if (num == x) count++;
        }
        return count;
    }
}
