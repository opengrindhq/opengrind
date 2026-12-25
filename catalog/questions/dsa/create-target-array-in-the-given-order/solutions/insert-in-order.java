class Solution {
    public int[] createTargetArray(int[] nums, int[] index) {
        List<Integer> target = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i], pos = index[i];
            // Everything from pos onward moves one place right, then value goes in.
            target.add(pos, value);
        }
        int[] result = new int[target.size()];
        for (int i = 0; i < result.length; i++) result[i] = target.get(i);
        return result;
    }
}
