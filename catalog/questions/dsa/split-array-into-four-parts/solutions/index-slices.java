class Solution {
    public List<List<Integer>> splitIntoFourParts(int[] nums) {
        int n = nums.length;
        int size = n / 4;
        int[] bounds = {0, size, 2 * size, 3 * size, n};
        List<List<Integer>> parts = new ArrayList<>();
        for (int p = 0; p < 4; p++) {
            List<Integer> part = new ArrayList<>();
            for (int i = bounds[p]; i < bounds[p + 1]; i++) {
                part.add(nums[i]);
            }
            parts.add(part);
        }
        return parts;
    }
}
