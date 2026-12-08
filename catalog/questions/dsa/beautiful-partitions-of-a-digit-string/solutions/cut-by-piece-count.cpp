#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int beautifulPartitions(string s, int k, int minLength) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        auto isPrime = [&](int i) {
            return s[i] == '2' || s[i] == '3' || s[i] == '5' || s[i] == '7';
        };
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (int piece = 0; piece < k; piece++) {
            // prefix[i]: the sum of ways[a] over starts a < i whose digit is prime.
            vector<long long> prefix(n + 1, 0);
            for (int a = 0; a < n; a++)
                prefix[a + 1] = (prefix[a] + (isPrime(a) ? ways[a] : 0)) % MOD;
            vector<long long> next(n + 1, 0);
            for (int i = minLength; i <= n; i++)
                if (!isPrime(i - 1)) next[i] = prefix[i - minLength + 1];
            ways = next;
        }
        return (int)ways[n];
    }
};
