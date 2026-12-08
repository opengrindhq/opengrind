class Solution {
    public int minXor(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int best = Integer.MAX_VALUE;
        for (int i = 0; i + 1 < ordered.length; i++) {
            best = Math.min(best, ordered[i] ^ ordered[i + 1]);
        }
        return best;
    }
}
