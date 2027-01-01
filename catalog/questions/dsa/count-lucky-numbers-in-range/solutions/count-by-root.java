class Solution {
    public long countLuckyNumbers(long l, long r) {
        long high = upTo(r);
        long low = upTo(l - 1);
        long answer = high - low;
        return answer;
    }

    private static long upTo(long n) {
        if (n <= 0) return 0;
        long root = (long) Math.sqrt((double) n);
        while (root * root > n) root--;
        while ((root + 1) * (root + 1) <= n) root++;
        long full = 3 * (root - 1); // every smaller root has all three of its lucky numbers
        long total = full;
        for (int k = 0; k < 3; k++) {
            long x = root * root + k * root;
            long counted = x <= n ? 1 : 0;
            total += counted;
        }
        return total;
    }
}
