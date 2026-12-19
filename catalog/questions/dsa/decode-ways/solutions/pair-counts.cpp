#include <string>
using namespace std;

class Solution {
public:
    int numDecodings(string s) {
        int before = 1;                    // ways to cut no digits at all: one, cut nothing
        int ways = s[0] != '0' ? 1 : 0;    // ways to cut the first digit
        for (size_t i = 1; i < s.size(); i++) {
            int now = 0;
            if (s[i] != '0') now += ways;  // the last piece is s[i] alone
            string pair = s.substr(i - 1, 2);
            if (stoi(pair) >= 10 && stoi(pair) <= 26) now += before;  // the last piece is the pair
            before = ways;
            ways = now;
        }
        return ways;
    }
};
