class Solution {
    public int countSequences(int length, int values, int changes) {
        final long MOD = 998244353L;
        if (changes > length - 1) return 0;
        long others = values - 1; // the values a changed element can take
        // counts[used] = sequences up to this position with exactly `used` changes.
        long[] counts = new long[changes + 1];
        counts[0] = values % MOD;
        for (int position = 1; position < length; position++) {
            long[] following = new long[changes + 1];
            for (int used = 0; used <= changes; used++) {
                long same = counts[used]; // repeat the last value
                long before = used > 0 ? counts[used - 1] : 0;
                long switched = before * others % MOD; // change to another value
                long ways = (same + switched) % MOD;
                following[used] = ways;
            }
            counts = following;
        }
        return (int) counts[changes];
    }
}
