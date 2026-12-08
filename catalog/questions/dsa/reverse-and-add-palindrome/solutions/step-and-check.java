class Solution {
    public long reverseAndAdd(int n) {
        final long limit = 4294967295L;
        long cur = n;
        for (int step = 0; ; step++) {
            String s = Long.toString(cur);
            String r = new StringBuilder(s).reverse().toString();
            if (s.equals(r)) return cur;
            if (step == 1000) return -1;
            cur += Long.parseLong(r);
            if (cur > limit) return -1;
        }
    }
}
