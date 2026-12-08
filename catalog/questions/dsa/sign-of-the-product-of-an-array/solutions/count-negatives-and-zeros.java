class Solution {
    public int arraySign(int[] nums) {
        int negatives = 0;
        for (int x : nums) {
            if (x == 0) return 0;
            if (x < 0) negatives++;
        }
        return negatives % 2 == 1 ? -1 : 1;
    }
}
