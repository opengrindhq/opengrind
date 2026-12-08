class Solution {
    public int semiOrderedPermutation(int[] nums) {
        int n = nums.length;
        int oneAt = 0, lastAt = 0;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) oneAt = i;
            if (nums[i] == n) lastAt = i;
        }
        int moves = oneAt + (n - 1 - lastAt);
        if (oneAt > lastAt) moves--;
        return moves;
    }
}
