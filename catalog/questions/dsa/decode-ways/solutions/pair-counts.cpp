#include <string>
using namespace std;

class Solution {
public:
    int numDecodings(string s) {
        int before = 1;
        int ways = s[0] != '0' ? 1 : 0;
        for (size_t i = 1; i < s.size(); i++) {
            int now = 0;
            if (s[i] != '0') now += ways;
            int two = (s[i - 1] - '0') * 10 + (s[i] - '0');
            if (two >= 10 && two <= 26) now += before;
            before = ways;
            ways = now;
        }
        return ways;
    }
};
