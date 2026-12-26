class Solution {
    public int reductionOperations(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        // A number makes one move for each different value below it, and that count is its level.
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
