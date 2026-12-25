class Solution {
    public boolean judgeSquareSum(int c) {
        long a = 0;
        while (a * a <= c) {
            long b = 0;
            while (b * b <= c) {
                long total = a * a + b * b;
                if (total == c) return true;
                b++;
            }
            a++;
        }
        return false;
    }
}
