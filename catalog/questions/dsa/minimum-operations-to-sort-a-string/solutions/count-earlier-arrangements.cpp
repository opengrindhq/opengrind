#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperationsToSort(string s) {
        const long long mod = 1000000007LL;
        int n = (int)s.size();
        vector<long long> fact(n + 1, 1), invFact(n + 1, 1);
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % mod;
        long long inv = 1, base = fact[n];
        for (long long e = mod - 2; e > 0; e >>= 1) {
            if (e & 1) inv = inv * base % mod;
            base = base * base % mod;
        }
        invFact[n] = inv;
        for (int i = n; i > 0; i--) invFact[i - 1] = invFact[i] * i % mod;

        vector<int> count(26, 0);
        for (char ch : s) count[ch - 'a']++;
        long long answer = 0;
        for (int i = 0; i < n; i++) {
            int letter = s[i] - 'a';
            long long smaller = 0;
            for (int c = 0; c < letter; c++) smaller += count[c];
            if (smaller > 0) {
                long long weight = 1;
                for (int c = 0; c < 26; c++) weight = weight * invFact[count[c]] % mod;
                answer = (answer + fact[n - i - 1] * weight % mod * smaller) % mod;
            }
            count[letter]--;
        }
        return (int)answer;
    }
};
