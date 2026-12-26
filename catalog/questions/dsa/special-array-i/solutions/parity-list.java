class Solution {
    public boolean isArraySpecial(int[] nums) {
        int[] parities = new int[nums.length];
        for (int i = 0; i < nums.length; i++) parities[i] = nums[i] % 2;
        for (int i = 1; i < parities.length; i++) {
            int prevParity = parities[i - 1];
            int curParity = parities[i];
            boolean sameParity = prevParity == curParity;
            if (sameParity) return false;
        }
        return true;
    }
}
