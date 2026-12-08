class Solution {
    public int[] wiggleSort(int[] nums) {
        int[] out = nums.clone();
        for (int i = 0; i + 1 < out.length; i++) {
            boolean up = i % 2 == 0;
            if ((up && out[i] > out[i + 1]) || (!up && out[i] < out[i + 1])) {
                int t = out[i];
                out[i] = out[i + 1];
                out[i + 1] = t;
            }
        }
        return out;
    }
}
