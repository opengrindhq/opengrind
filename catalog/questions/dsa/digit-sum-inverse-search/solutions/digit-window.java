class Solution {
    public long[] digitSumInverse(long n) {
        // An answer x is at least n minus 9 times the number of digits of n.
        int digits = String.valueOf(n).length();
        long low = Math.max(1L, n - 9L * digits);
        List<Long> answers = new ArrayList<>();
        for (long x = low; x < n; x++) {
            long sum = 0;
            for (long y = x; y > 0; y /= 10) sum += y % 10;
            if (x + sum == n) answers.add(x);
        }
        if (answers.isEmpty()) return new long[] {-1};
        long[] out = new long[answers.size()];
        for (int i = 0; i < out.length; i++) out[i] = answers.get(i);
        return out;
    }
}
