#include <string>
using namespace std;

class Solution {
public:
    int countHomogenous(string s) {
        const long long MOD = 1000000007LL;
        long long total = 0, run = 0;  // run: how many uniform substrings end at the current letter
        for (size_t i = 0; i < s.size(); i++) {
            run = (i > 0 && s[i] == s[i - 1]) ? run + 1 : 1;
            total = (total + run) % MOD;
        }
        return (int)total;
    }
};
