class Solution {
    public boolean checkPerfectNumber(int num) {
        long total = 0;
        for (int d = 1; d < num; d++) {
            int remainder = num % d;
            if (remainder == 0) total += d;
        }
        return total == num;
    }
}
