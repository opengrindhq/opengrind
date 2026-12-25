#include <string>
using namespace std;

class Solution {
public:
    int countHomogenous(string s) {
        const long long MOD = 1000000007LL;
        long long total = 0, ending = 0;  // ending: how many uniform substrings end at the current letter
        for (size_t i = 0; i < s.size(); i++) {
            ending = (i > 0 && s[i] == s[i - 1]) ? ending + 1 : 1;
            total = (total + ending) % MOD;
        }
        return (int)total;
    }
};
