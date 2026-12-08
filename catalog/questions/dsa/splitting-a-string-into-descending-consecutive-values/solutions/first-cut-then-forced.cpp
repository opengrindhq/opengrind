#include <string>
using namespace std;

class Solution {
public:
    bool splitString(string s) {
        int n = s.size();
        for (int first = 1; first < n; first++) {
            // A value of sixteen or more digits can't be followed by a piece short enough to match, so such cuts are skipped.
            long long value = 0;
            bool tooBig = false;
            for (int i = 0; i < first; i++) {
                value = value * 10 + (s[i] - '0');
                if (value >= 1000000000000000LL) {
                    tooBig = true;
                    break;
                }
            }
            if (tooBig || value == 0) continue;
            int pos = first;
            long long want = value - 1;
            while (want >= 0) {
                if (want == 0) {
                    bool onlyZeros = true;
                    for (int i = pos; i < n; i++) {
                        if (s[i] != '0') onlyZeros = false;
                    }
                    if (onlyZeros) return true;
                    break;
                }
                string digits = to_string(want);
                int start = pos;
                while (start < n && s[start] == '0') start++;
                if (s.compare(start, digits.size(), digits) != 0) break;
                pos = start + (int)digits.size();
                want--;
                if (pos == n) return true;
            }
        }
        return false;
    }
};
