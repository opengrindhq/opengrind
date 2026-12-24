class Solution {
    public int[] wiggleSort(int[] nums) {
        int[] out = nums.clone();
        for (int i = 0; i + 1 < out.length; i++) {
            int left = out[i], right = out[i + 1];
            boolean valley = i % 2 == 0;
            if ((valley && left > right) || (!valley && left < right)) {
                out[i] = right;
                out[i + 1] = left;
            }
        }
        return out;
    }
}
