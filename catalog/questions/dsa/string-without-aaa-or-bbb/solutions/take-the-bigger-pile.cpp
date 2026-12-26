#include <string>
using namespace std;

class Solution {
public:
    string stringWithoutAaaOrBbb(int a, int b) {
        string out;
        while (a > 0 || b > 0) {
            char bigger = a >= b ? 'a' : 'b'; // level piles: a goes first
            char pick = bigger;
            size_t n = out.size();
            // The last two letters are both this one: it waits, and the other letter goes in.
            if (n >= 2 && out[n - 1] == bigger && out[n - 2] == bigger) {
                pick = bigger == 'a' ? 'b' : 'a';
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
