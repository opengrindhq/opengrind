class Solution {
    public boolean checkPerfectNumber(int num) {
        if (num < 2) return false;
        long total = 1;
        for (long d = 2; d * d <= num; d++) {
            long remainder = num % d;
            long other = num / d;
            if (remainder == 0) {
                total += d;
                if (other != d) total += other;
            }
        }
        return total == num;
    }
}
