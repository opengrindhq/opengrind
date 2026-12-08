class Solution {
    public boolean isReachable(int targetX, int targetY) {
        int a = targetX;
        int b = targetY;
        while (b != 0) {
            int next = a % b;
            a = b;
            b = next;
        }
        return (a & (a - 1)) == 0;
    }
}
