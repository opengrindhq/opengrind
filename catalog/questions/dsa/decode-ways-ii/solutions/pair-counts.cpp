#include <string>
using namespace std;

class Solution {
    // How many letters c can be on its own.
    static long long single(char c) {
        if (c == '*') return 9;
        return c == '0' ? 0 : 1;
    }

    // How many codes from 10 to 26 the two characters p and c can make.
    static long long pair(char p, char c) {
        if (p == '1') return c == '*' ? 9 : 1;
        if (p == '2') return c == '*' ? 6 : (c <= '6' ? 1 : 0);
        if (p == '*') return c == '*' ? 15 : (c <= '6' ? 2 : 1);
        return 0;
    }

public:
    int numDecodings(string s) {
        const long long MOD = 1000000007LL;
        // prev1: the ways for the characters so far. prev2: the ways without the last of them.
        long long prev2 = 1, prev1 = single(s[0]);
        for (size_t i = 1; i < s.size(); i++) {
            char p = s[i - 1], c = s[i];     // the last two characters
            long long alone = single(c);     // the last piece is c on its own
            long long paired = pair(p, c);   // the last piece is p and c together
            long long cur = (alone * prev1 + paired * prev2) % MOD;
            prev2 = prev1;
            prev1 = cur;
        }
        return (int)prev1;
    }
};
