class Solution {
    public boolean canMeasureWater(int x, int y, int target) {
        if (target > x + y) return false;
        int a = x, b = y;
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        int over = target % a;
        return over == 0;
    }
}
