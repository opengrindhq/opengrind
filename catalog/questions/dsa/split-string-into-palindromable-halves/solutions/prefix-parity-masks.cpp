#include <string>
using namespace std;

class Solution {
public:
    bool canSplit(string& s) {
        int total = 0;
        for (char ch : s) total ^= 1 << (ch - 'a');
        int prefix = 0;
        for (size_t cut = 1; cut < s.size(); cut++) {
            prefix ^= 1 << (s[cut - 1] - 'a');
            int suffix = total ^ prefix;
            if (__builtin_popcount(prefix) <= 2 && __builtin_popcount(suffix) <= 2) return true;
        }
        return false;
    }
};
