#include <string>
using namespace std;

class Solution {
    // One sweep: copies s without any copy of the pair found on the way.
    string without(const string& s, const string& pair) {
        string kept;
        size_t i = 0;
        while (i < s.size()) {
            if (s.compare(i, 2, pair) == 0) {
                i += 2;
            } else {
                kept += s[i++];
            }
        }
        return kept;
    }

public:
    bool isValid(string s) {
        string previous;  // s is never empty at first, so the loop starts
        while (previous != s) {
            previous = s;
            s = without(without(without(s, "()"), "[]"), "{}");
        }
        return s.empty();
    }
};
