class Solution {
    public int[] parityLabelsSorted(int[] nums) {
        int zeros = 0;
        for (int x : nums) {
            if (x % 2 == 0) zeros++;
        }
        int[] out = new int[nums.length];
        for (int i = zeros; i < out.length; i++) {
            out[i] = 1;
        }
        return out;
    }
}
