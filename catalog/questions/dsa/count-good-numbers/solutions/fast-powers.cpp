class Solution {
public:
    int countGoodNumbers(long long n) {
        const long long mod = 1000000007LL;
        // Even positions are 0, 2, 4, ...; there are (n + 1) / 2 of them. The rest are odd.
        long long evenPositions = (n + 1) / 2;
        long long oddPositions = n / 2;
        long long evenWays = power(5, evenPositions, mod);
        long long oddWays = power(4, oddPositions, mod);
        long long total = evenWays * oddWays % mod;
        return (int)total;
    }

private:
    long long power(long long base, long long exp, long long mod) {
        long long result = 1;
        long long left = exp;
        while (left > 0) {
            if (left % 2 == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            left /= 2;
        }
        return result;
    }
};
