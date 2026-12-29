using namespace std;

class Solution {
public:
    int maxNiceDivisors(int primeFactors) {
        const long long mod = 1000000007LL;
        long long k = primeFactors;
        if (k <= 3) return (int)k;
        // threes: how many primes get the power 3. last: what the leftover factors multiply the count by.
        long long threes, last;
        if (k % 3 == 0) {
            threes = k / 3;
            last = 1;
        } else if (k % 3 == 1) {
            // One left over: with one of the threes it makes 4, which beats 3 * 1.
            threes = (k - 4) / 3;
            last = 4;
        } else {
            threes = k / 3;
            last = 2;
        }
        // Fast power: 3 to the power threes, modulo mod.
        long long result = 1, base = 3;
        long long copies = threes;
        while (copies > 0) {
            if (copies % 2 == 1) result = result * base % mod;
            base = base * base % mod;
            copies /= 2;
        }
        long long total = result * last % mod;
        return (int)total;
    }
};
