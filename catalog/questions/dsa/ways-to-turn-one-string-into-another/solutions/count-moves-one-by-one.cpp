#include <string>
using namespace std;

class Solution {
public:
    int numberOfWays(string s, string t, long long k) {
        const long long MOD = 1000000007LL;
        long long n = (long long)s.size();
        string doubled = s + s;
        if (doubled.find(t) == string::npos) {
            return 0;
        }
        long long period = (long long)doubled.find(s, 1);
        long long copies = n / period;
        long long same = (s == t) ? 1 : 0;
        // After each move: ways to stand on the start, and ways to stand on one fixed other rotation.
        long long start = 1, other = 0;
        for (long long i = 0; i < k; i++) {
            long long nextStart = (n - 1) * other % MOD;
            long long nextOther = (start + (n - 2) * other) % MOD;
            start = nextStart;
            other = nextOther;
        }
        return (int)((same * start + (copies - same) * other) % MOD);
    }
};
