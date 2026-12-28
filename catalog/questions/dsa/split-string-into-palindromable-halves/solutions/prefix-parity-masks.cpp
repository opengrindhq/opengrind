#include <string>
using namespace std;

class Solution {
public:
    bool canSplit(string& s) {
        int total = 0;
        for (char ch : s) total ^= 1 << (ch - 'a');
        int prefix = 0;
        for (size_t cut = 1; cut < s.size(); cut++) {
            char moved = s[cut - 1];
            prefix ^= 1 << (moved - 'a');
            int suffix = total ^ prefix;
            int leftOdd = __builtin_popcount(prefix);
            int rightOdd = __builtin_popcount(suffix);
            if (leftOdd <= 2 && rightOdd <= 2) return true;
        }
        return false;
    }
};
