#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int possibleStringCount(string word, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> runs;
        for (size_t i = 0; i < word.size();) {
            size_t j = i;
            while (j < word.size() && word[j] == word[i]) j++;
            runs.push_back((long long)(j - i));
            i = j;
        }
        long long total = 1;
        for (long long length : runs) total = total * length % MOD;
        int r = (int)runs.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int)total;

        int K = k - r;
        int top = k + r + 2;
        vector<long long> fact(top + 1, 1), inv(top + 1, 1);
        for (int i = 1; i <= top; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[top] = power(fact[top], MOD - 2, MOD);
        for (int i = top; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;

        vector<long long> Q(K, 0);
        Q[0] = 1;
        for (long long lengthValue : runs) {
            int length = (int)lengthValue;
            if (length >= K) continue;
            for (int j = K - 1; j >= length; j--) Q[j] = ((Q[j] - Q[j - length]) % MOD + MOD) % MOD;
        }

        long long shortSum = 0;
        for (int j = 0; j < K; j++) {
            int m = K - 1 - j + r;
            long long c = fact[m] * inv[r] % MOD * inv[m - r] % MOD;
            shortSum = (shortSum + Q[j] * c) % MOD;
        }
        return (int)(((total - shortSum) % MOD + MOD) % MOD);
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
