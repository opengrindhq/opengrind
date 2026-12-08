class Solution {
    public int countDigits(String x) {
        long n = Long.parseLong(x);
        int count = 0;
        while (n > 0) {
            n /= 10;
            count++;
        }
        return count;
    }
}
