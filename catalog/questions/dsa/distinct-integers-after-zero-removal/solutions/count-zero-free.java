class Solution {
    public long distinctAfterZeroRemoval(long n) {
        String digits = Long.toString(n);
        int k = digits.length();
        long total = 0;
        for (int d = 1; d < k; d++) total += power9(d);
        for (int i = 0; i < k; i++) {
            int c = digits.charAt(i) - '0';
            if (c == 0) return total;
            total += (long) (c - 1) * power9(k - i - 1);
        }
        return total + 1;
    }

    private long power9(int e) {
        long p = 1;
        for (int j = 0; j < e; j++) p *= 9;
        return p;
    }
}
