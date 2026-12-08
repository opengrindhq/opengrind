#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctSubsequences(string s) {
        const long long MOD = 1000000007LL;
        vector<long long> ends(26, 0);
        for (char ch : s) {
            long long total = 0;
            for (long long e : ends) total += e;
            ends[ch - 'a'] = (total + 1) % MOD;
        }
        long long answer = 0;
        for (long long e : ends) answer += e;
        return (int)(answer % MOD);
    }
};
