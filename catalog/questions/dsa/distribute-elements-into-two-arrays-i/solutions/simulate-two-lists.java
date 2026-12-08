class Solution {
    public int[] resultArray(int[] nums) {
        List<Integer> first = new ArrayList<>();
        List<Integer> second = new ArrayList<>();
        first.add(nums[0]);
        second.add(nums[1]);
        for (int i = 2; i < nums.length; i++) {
            if (first.get(first.size() - 1) > second.get(second.size() - 1)) {
                first.add(nums[i]);
            } else {
                second.add(nums[i]);
            }
        }
        first.addAll(second);
        int[] result = new int[first.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = first.get(i);
        }
        return result;
    }
}
