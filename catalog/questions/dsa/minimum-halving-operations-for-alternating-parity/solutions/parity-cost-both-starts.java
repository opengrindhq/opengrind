class Solution {
    private int cost(int x, int parity) {
        int k = 0;
        while (x % 2 != parity) {
            x /= 2;
            k++;
        }
        return k;
    }

    public int minHalvingOperations(int[] nums) {
        int startEven = 0, startOdd = 0;
        for (int i = 0; i < nums.length; i++) {
            startEven += cost(nums[i], i % 2);
            startOdd += cost(nums[i], (i + 1) % 2);
        }
        return Math.min(startEven, startOdd);
    }
}
