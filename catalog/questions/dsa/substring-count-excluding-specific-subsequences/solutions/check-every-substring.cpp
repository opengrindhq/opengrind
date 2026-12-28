#include <string>
using namespace std;

class Solution {
    bool hasSubsequence(const string& text, const string& pattern) {
        int matched = 0;
        for (char ch : text) {
            if (ch == pattern[matched]) {
                matched++;
                if (matched == (int)pattern.size()) {
                    return true;
                }
            }
        }
        return false;
    }

public:
    int countSubstrings(string s, string t) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int good = 0;
            for (int end = start; end < n; end++) {
                if (!hasSubsequence(s.substr(start, end - start + 1), t)) {
                    good++;
                }
            }
            total += good;
        }
        return total;
    }
};
