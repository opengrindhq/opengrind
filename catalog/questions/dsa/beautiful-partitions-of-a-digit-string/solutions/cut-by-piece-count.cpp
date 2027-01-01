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
            // prefix[i]: the sum of before[start] over starts below i whose digit is prime.
            vector<long long> prefix(n + 1, 0);
            for (int start = 0; start < n; start++)
                prefix[start + 1] = (prefix[start] + (isPrime(start) ? before[start] : 0)) % MOD;
            ways.assign(n + 1, 0);
            for (int end = minLength; end <= n; end++) {
                if (!isPrime(end - 1)) {
                    // A later start would leave this piece shorter than minLength.
                    int lastStart = end - minLength;
                    long long total = prefix[lastStart + 1];
                    ways[end] = total;
                }
            }
        }
        return (int)ways[n];
    }
};
