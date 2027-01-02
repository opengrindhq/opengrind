class Solution {
    public int maxJump(int[] stones) {
        int longest = stones[1] - stones[0]; // with two stones, this is the only jump
        for (int i = 2; i < stones.length; i++) {
            // Only one trip can land on stones[i - 1]; the other has to jump over it.
            int jump = stones[i] - stones[i - 2];
            longest = Math.max(longest, jump);
        }
        return longest;
    }
}
