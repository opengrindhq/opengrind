class Solution {
    public int[] swapTwoNumbers(int x, int y) {
        x ^= y;
        y ^= x;
        x ^= y;
        return new int[]{x, y};
    }
}
