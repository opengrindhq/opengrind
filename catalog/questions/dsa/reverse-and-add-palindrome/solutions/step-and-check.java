class Solution {
    public long reverseAndAdd(int n) {
        final long limit = 4294967295L;
        final int most = 1000;  // additions allowed
        long cur = n;
        int step = 0;  // additions made so far
        while (true) {
            String s = Long.toString(cur);
            String back = new StringBuilder(s).reverse().toString();
            if (s.equals(back)) return cur;
            if (step == most) return -1;
            long reverse = Long.parseLong(back);  // leading zeros disappear here
            cur += reverse;
            step++;
            if (cur > limit) return -1;
        }
    }
}
