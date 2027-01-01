#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialDigitNumbers(int d, int e, int f) {
        const long long MOD = 1000000007LL;
        // Sieve the primes up to position d.
        vector<bool> isPrime(d + 2, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int i = 2; i * i <= d + 1; i++)
            if (isPrime[i])
                for (int j = i * i; j <= d + 1; j += i)
                    isPrime[j] = false;
        // ways[r] counts the prefixes so far whose value leaves remainder r mod e.
        vector<long long> ways(e, 0);
        ways[0] = 1;
        for (int k = 1; k <= d; k++) {
            vector<int> allowed;
            if (isPrime[k]) allowed = {2, 3, 5, 7};
            else if (k == 1) allowed = {1, 4, 6, 8, 9};
            else allowed = {0, 1, 4, 6, 8, 9};
            vector<long long> before = ways;
            ways.assign(e, 0);
            // Only a remainder some prefix leaves has anything to extend.
            vector<int> reached;
            for (int r = 0; r < e; r++)
                if (before[r] > 0) reached.push_back(r);
            for (int r : reached) {
                // The new remainder each digit leads to.
                vector<int> landed;
                for (int c : allowed) landed.push_back((r * 10 + c) % e);
                for (int nr : landed) ways[nr] = (ways[nr] + before[r]) % MOD;
            }
        }
        return (int)(ways[f] % MOD);
    }
};
