class Solution {
    public long[] digitsTwoFive(long limit) {
        List<Long> result = new ArrayList<>();
        for (long n = 1; n < limit; n++) {
            // no digit besides 2 and 5
            if (Long.toString(n).matches("[25]+")) result.add(n);
        }
        long[] out = new long[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
