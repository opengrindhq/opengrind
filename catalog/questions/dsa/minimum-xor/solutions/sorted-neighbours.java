class Solution {
    public int minXor(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < ordered.length - 1; i++) {
            int low = ordered[i];
            int high = ordered[i + 1];
            int value = low ^ high;
            if (value < best) {
                best = value;
            }
        }
        return best;
    }
}
