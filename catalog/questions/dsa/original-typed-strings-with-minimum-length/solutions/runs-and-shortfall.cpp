#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int possibleStringCount(string word, int k) {
        const long long MOD = 1000000007LL;
        vector<int> runs;
        for (size_t i = 0; i < word.size();) {
            size_t j = i;
            while (j < word.size() && word[j] == word[i]) j++;
            runs.push_back((int)(j - i));
            i = j;
        }
        long long total = 1;
        for (int length : runs) total = total * length % MOD;
        int r = (int)runs.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int)total;

        // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
        int need = k - r;
        int top = k + r + 2;
        vector<long long> fact(top + 1, 1), inv(top + 1, 1);
        for (int i = 1; i <= top; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[top] = power(fact[top], MOD - 2, MOD);
        for (int i = top; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;

        // Pretend a run can give any number of extra letters. Going past a run's limit takes `length` extra letters.
        // forced[j] is the ways to push some runs past their limit with j extra letters: taken off for an odd number of runs.
        vector<long long> forced(need, 0);
        forced[0] = 1;
        for (int length : runs) {
            if (length >= need) continue;
            vector<long long> moved(need, 0);
            for (int j = length; j < need; j++) moved[j] = forced[j - length];
            for (int j = 0; j < need; j++) forced[j] = (forced[j] - moved[j] + MOD) % MOD;
        }

        long long shortTexts = 0;
        for (int j = 0; j < need; j++) {
            // Up to `spare` extra letters are left to spread over the r runs, with no limit.
            int spare = need - 1 - j;
            long long spread = fact[spare + r] * inv[r] % MOD * inv[spare] % MOD;
            shortTexts = (shortTexts + forced[j] * spread) % MOD;
        }
        return (int)(((total - shortTexts) % MOD + MOD) % MOD);
    }

private:
    static long long power(long long base, long long exp, long long mod) {
        long long result = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
};
