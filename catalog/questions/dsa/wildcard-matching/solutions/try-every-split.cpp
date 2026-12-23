#include <string>
using namespace std;

class Solution {
    bool matchFrom(const string& s, const string& p, int i, int j) {
        int n = s.size(), m = p.size();
        // Plain characters and question marks are matched one at a time; each star tries every place it could stop.
        while (j < m && p[j] != '*') {
            if (i < n && (p[j] == '?' || p[j] == s[i])) {
                i++;
                j++;
            } else {
                return false;
            }
        }
        if (j == m) {
            return i == n;
        }
        for (int stop = i; stop <= n; stop++) {
            // The star takes the text from i up to, not including, stop.
            bool matched = matchFrom(s, p, stop, j + 1);
            if (matched) {
                return true;
            }
        }
        return false;
    }

public:
    bool isMatch(string s, string p) {
        return matchFrom(s, p, 0, 0);
    }
};
