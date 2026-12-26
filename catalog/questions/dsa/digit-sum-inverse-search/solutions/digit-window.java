class Solution {
    public long[] digitSumInverse(long n) {
        // An answer x sits below n by exactly its digit sum. It has no more digits than n,
        // and a digit is at most 9, so the gap is at most 9 for each digit of n.
        int digits = String.valueOf(n).length();
        long maxGap = 9L * digits;
        long low = Math.max(1L, n - maxGap);
        List<Long> answers = new ArrayList<>();
        for (long x = low; x < n; x++) {
            long digitSum = 0;
            for (long y = x; y > 0; y /= 10) digitSum += y % 10;
            long total = x + digitSum;
            if (total == n) answers.add(x);
        }
        if (answers.isEmpty()) return new long[] {-1};
        long[] out = new long[answers.size()];
        for (int i = 0; i < out.length; i++) out[i] = answers.get(i);
        return out;
    }
}
