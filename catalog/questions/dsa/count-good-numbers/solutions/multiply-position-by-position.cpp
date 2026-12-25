class Solution {
public:
    int countGoodNumbers(long long n) {
        const long long mod = 1000000007LL;
        long long total = 1;
        for (long long i = 0; i < n; i++) {
            long long choices = i % 2 == 0 ? 5 : 4;
            total = total * choices % mod;
        }
        return (int)total;
    }
};
