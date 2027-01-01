#include <string>
using namespace std;

class Solution {
public:
    string maxValue(string n, int x) {
        char digit = (char)('0' + x);
        bool negative = n[0] == '-';
        size_t start = negative ? 1 : 0;
        string best;
        for (size_t i = start; i <= n.size(); i++) {
            string candidate = n.substr(0, i) + digit + n.substr(i);
            // Every candidate has the same length, so comparing them as text compares their sizes.
            bool better = negative ? candidate < best : candidate > best;
            if (best.empty() || better) {
                best = candidate;
            }
        }
        return best;
    }
};
