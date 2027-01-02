class Solution {
    public int[] resultArray(int[] nums) {
        List<Integer> first = new ArrayList<>();
        List<Integer> second = new ArrayList<>();
        first.add(nums[0]);
        second.add(nums[1]);
        for (int i = 2; i < nums.length; i++) {
            int endFirst = first.get(first.size() - 1);
            int endSecond = second.get(second.size() - 1);
            if (endFirst > endSecond) {
                first.add(nums[i]);
            } else {
                second.add(nums[i]);
            }
        }
        int[] result = new int[nums.length];
        int k = 0;
        for (int value : first) result[k++] = value;
        for (int value : second) result[k++] = value;
        return result;
    }
}
