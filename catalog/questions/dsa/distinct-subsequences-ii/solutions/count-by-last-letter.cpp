#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctSubsequences(string s) {
        const long long MOD = 1000000007LL;
        // ends[k] is how many different strings so far end with letter k (a is 0).
        vector<long long> ends(26, 0);
        for (char ch : s) {
            int k = ch - 'a';
            long long total = 1;  // the empty string
            for (long long e : ends) total += e;
            total %= MOD;
            // Each of them gains this letter. That makes every string ending in it, the old ones
            // included, so the old count is replaced.
            ends[k] = total;
        }
        long long answer = 0;
        for (long long e : ends) answer += e;
        return (int)(answer % MOD);
    }
};
