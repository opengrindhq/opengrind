class Solution {
    public int reductionOperations(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        // Each value must step down through every distinct value below it, one level at a time.
        long moves = 0;
        int level = 0;
        for (int i = 1; i < ordered.length; i++) {
            if (ordered[i] != ordered[i - 1]) {
                level++;
            }
            moves += level;
        }
        return (int) moves;
    }
}
