import java.util.Arrays;

class Solution {
    public int[] wiggleSort(int[] nums) {
        int[] out = nums.clone();
        Arrays.sort(out);
        for (int i = 1; i + 1 < out.length; i += 2) {
            int left = out[i], right = out[i + 1];
            out[i] = right;
            out[i + 1] = left;
        }
        return out;
    }
}
