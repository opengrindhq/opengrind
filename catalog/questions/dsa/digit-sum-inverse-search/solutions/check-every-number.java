class Solution {
    public long[] digitSumInverse(long n) {
        List<Long> answers = new ArrayList<>();
        for (long x = 1; x < n; x++) {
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
