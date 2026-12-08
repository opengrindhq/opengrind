class Solution {
    public boolean sumOfNumberAndReverse(int num) {
        for (int x = 0; x <= num; x++) {
            int reversed = 0;
            for (int y = x; y > 0; y /= 10) {
                reversed = reversed * 10 + y % 10;
            }
            if (x + reversed == num) return true;
        }
        return false;
    }
}
