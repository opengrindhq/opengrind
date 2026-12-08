#include <string>
using namespace std;

class Solution {
public:
    int numDecodings(string s) {
        const long long MOD = 1000000007LL;
        auto single = [](char c) -> long long {
            if (c == '*') return 9;
            return c == '0' ? 0 : 1;
        };
        auto pair = [](char p, char c) -> long long {
            if (p == '1') return c == '*' ? 9 : 1;
            if (p == '2') return c == '*' ? 6 : (c <= '6' ? 1 : 0);
            if (p == '*') return c == '*' ? 15 : (c <= '6' ? 2 : 1);
            return 0;
        };
        long long prev2 = 1, prev1 = single(s[0]);
        for (size_t i = 1; i < s.size(); i++) {
            long long cur = (single(s[i]) * prev1 + pair(s[i - 1], s[i]) * prev2) % MOD;
            prev2 = prev1;
            prev1 = cur;
        }
        return (int)prev1;
    }
};
