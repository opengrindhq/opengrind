#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int countBinarySubstrings(string s) {
        int prev = 0;  // length of the block before the current one
        int cur = 0;   // length of the current block
        int total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            cur++;
            if (i + 1 == s.size() || s[i + 1] != s[i]) {
                int shorter = min(prev, cur);
                total += shorter;
                prev = cur;
                cur = 0;
            }
        }
        return total;
    }
};
