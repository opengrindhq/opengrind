class Solution {
    public boolean isReachable(int targetX, int targetY) {
        int a = targetX;
        int b = targetY;
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        int shared = a;
        return (shared & (shared - 1)) == 0;
    }
}
