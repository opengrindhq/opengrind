#include <string>
#include <vector>
using namespace std;

const long long MOD = 1000000007LL;

long long powMod(long long base, long long exp) {
    long long result = 1;
    base %= MOD;
    while (exp > 0) {
        if (exp & 1) result = result * base % MOD;
        base = base * base % MOD;
        exp >>= 1;
    }
    return result;
}

class Solution {
public:
    int countSentenceAnagrams(string s) {
        int n = s.size();
        vector<long long> fact(n + 1, 1), invFact(n + 1, 1);
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[n] = powMod(fact[n], MOD - 2);
        for (int i = n; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;

        long long total = 1;
        int i = 0;
        while (i < n) {
            int j = i;
            int letters[26] = {0};
            while (j < n && s[j] != ' ') {
                letters[s[j] - 'a']++;
                j++;
            }
            long long ways = fact[j - i];
            for (int c : letters) ways = ways * invFact[c] % MOD;
            total = total * ways % MOD;
            i = j + 1;
        }
        return (int)total;
    }
};
