class Solution {
    public long makeIntegerBeautiful(long n, int target) {
        long x = 0;
        while (true) {
            long m = n + x;
            String digits = Long.toString(m);
            int digitSum = 0;
            for (char d : digits.toCharArray()) digitSum += d - '0';
            if (digitSum <= target) return x;
            x++;
        }
    }
}
