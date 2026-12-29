#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperationsToSort(string s) {
        const long long mod = 1000000007LL;
        int n = (int)s.size();
        vector<long long> fact(n + 1, 1), invFact(n + 1, 1);
        for (int k = 1; k <= n; k++) fact[k] = fact[k - 1] * k % mod;
        // invFact[k] divides by fact[k] under the modulus.
        long long inv = 1, base = fact[n];
        for (long long e = mod - 2; e > 0; e >>= 1) {
            if (e & 1) inv = inv * base % mod;
            base = base * base % mod;
        }
        invFact[n] = inv;
        for (int k = n; k > 0; k--) invFact[k - 1] = invFact[k] * k % mod;

        vector<int> count(26, 0);
        for (char ch : s) count[ch - 'a']++;
        long long answer = 0;
        for (int i = 0; i < n; i++) {
            int letter = s[i] - 'a';
            long long smaller = 0;
            for (int c = 0; c < letter; c++) smaller += count[c];
            long long orders = fact[n - i - 1];  // orders of the letters behind this place
            long long toldApart = smaller * orders % mod;  // as if equal letters were different
            long long added = toldApart;
            if (smaller > 0) {
                for (int c : count) added = added * invFact[c] % mod;  // c equal letters in any order are one string
            }
            answer = (answer + added) % mod;
            count[letter]--;
        }
        return (int)answer;
    }
};
