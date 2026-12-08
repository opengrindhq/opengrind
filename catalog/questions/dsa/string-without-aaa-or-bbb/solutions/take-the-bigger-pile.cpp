#include <string>
using namespace std;

class Solution {
public:
    string stringWithoutAaaOrBbb(int a, int b) {
        string out;
        while (a > 0 || b > 0) {
            char pick = a >= b ? 'a' : 'b';
            size_t n = out.size();
            // Two of the same letter already at the end: the next one must be the other letter.
            if (n >= 2 && out[n - 1] == pick && out[n - 2] == pick) {
                pick = pick == 'a' ? 'b' : 'a';
            }
            if (pick == 'a') {
                a--;
            } else {
                b--;
            }
            out.push_back(pick);
        }
        return out;
    }
};
