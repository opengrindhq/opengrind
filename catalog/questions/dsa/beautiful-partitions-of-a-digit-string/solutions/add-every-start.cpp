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
        // ways[i]: ways to split the first i digits into the pieces counted so far.
        vector<long long> ways(n + 1, 0);
        ways[0] = 1;
        for (int piece = 1; piece <= k; piece++) {
            vector<long long> before = ways;
            ways.assign(n + 1, 0);
            // This many pieces can't end before piece * minLength digits.
            for (long long end = (long long)piece * minLength; end <= n; end++) {
                int lastStart = end - minLength;
                long long total = 0;
                if (!isPrime(end - 1)) {
                    for (int start = 0; start <= lastStart; start++)
                        if (isPrime(start)) total += before[start];
                }
                ways[end] = total % MOD;
            }
        }
        return (int)ways[n];
    }
};
