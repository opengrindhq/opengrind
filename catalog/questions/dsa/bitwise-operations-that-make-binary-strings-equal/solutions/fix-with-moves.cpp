#include <string>
using namespace std;

class Solution {
public:
    bool makeStringsEqual(string s, string target) {
        if (s == target) return true;
        size_t keeper = target.find('1');  // this position must end as 1, so it can hold a 1 throughout
        size_t giver = s.find('1');
        if (keeper == string::npos || giver == string::npos) return false;

        size_t n = s.size();
        string bits = s;
        for (size_t step = 0; step < n; step++) {
            size_t at = (keeper + step) % n;  // the keeper first, then round the rest
            char held = bits[at];
            char wanted = target[at];
            if (held == wanted) continue;
            size_t i = keeper;
            size_t j = at == keeper ? giver : at;
            int a = bits[i] - '0', b = bits[j] - '0';
            bits[i] = '0' + (a | b);
            bits[j] = '0' + (a ^ b);
        }
        return bits == target;
    }
};
