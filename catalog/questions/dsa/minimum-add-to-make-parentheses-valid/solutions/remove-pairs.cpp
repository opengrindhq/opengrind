#include <string>
using namespace std;

class Solution {
    // One pass: copies s without any "()" found on the way.
    string withoutPairs(const string& s) {
        string kept;
        size_t i = 0;
        while (i < s.size()) {
            if (s.compare(i, 2, "()") == 0) {
                i += 2;
            } else {
                kept += s[i++];
            }
        }
        return kept;
    }

public:
    int minAddToMakeValid(string s) {
        // Each "()" pair needs no insertion, so drop pairs until none are left.
        while (s.find("()") != string::npos) {
            s = withoutPairs(s);
        }
        return s.size();
    }
};
