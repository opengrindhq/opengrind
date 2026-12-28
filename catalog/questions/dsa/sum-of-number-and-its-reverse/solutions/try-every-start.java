class Solution {
    public boolean sumOfNumberAndReverse(int num) {
        for (int x = 0; x <= num; x++) {
            int reverse = 0;
            for (int y = x; y > 0; y /= 10) {
                reverse = reverse * 10 + y % 10;
            }
            int total = x + reverse;
            if (total == num) return true;
        }
        return false;
    }
}
