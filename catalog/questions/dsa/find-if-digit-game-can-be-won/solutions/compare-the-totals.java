class Solution {
    public boolean canAliceWin(int[] nums) {
        int singles = 0, doubles = 0;
        for (int x : nums) {
            if (x < 10) {
                singles += x;
            } else {
                doubles += x;
            }
        }
        return singles != doubles;
    }
}
