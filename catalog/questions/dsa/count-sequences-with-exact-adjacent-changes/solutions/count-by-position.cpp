class Solution {
public:
    int countSequences(int length, int values, int changes) {
        const long long MOD = 998244353;
        if (changes > length - 1) return 0;
        long long others = values - 1;  // the values a changed element can take
        // counts[used] = sequences up to this position with exactly `used` changes.
        vector<long long> counts(changes + 1, 0);
        counts[0] = values % MOD;
        for (int position = 1; position < length; position++) {
            vector<long long> following(changes + 1, 0);
            for (int used = 0; used <= changes; used++) {
                long long same = counts[used];  // repeat the last value
                long long before = used > 0 ? counts[used - 1] : 0;
                long long switched = before * others % MOD;  // change to another value
                long long ways = (same + switched) % MOD;
                following[used] = ways;
            }
            counts = following;
        }
        return (int)counts[changes];
    }
};
