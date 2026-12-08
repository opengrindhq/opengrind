#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasAllCodes(string s, int k) {
        int total = 1 << k;
        int n = (int)s.size();
        if (n - k + 1 < total) return false;
        int mask = total - 1;
        vector<bool> seen(total, false);
        int found = 0, code = 0;
        for (int i = 0; i < n; i++) {
            code = ((code << 1) | (s[i] == '1' ? 1 : 0)) & mask;
            if (i >= k - 1 && !seen[code]) {
                seen[code] = true;
                if (++found == total) return true;
            }
        }
        return false;
    }
};
