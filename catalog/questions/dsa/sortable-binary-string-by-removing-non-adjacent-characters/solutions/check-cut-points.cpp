#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSortable(string s) {
        int n = s.size();
        // cleanLeft[p]: the first p characters have no two side-by-side zeros.
        vector<bool> cleanLeft(n + 1, true), cleanRight(n + 1, true);
        for (int p = 2; p <= n; p++)
            cleanLeft[p] = cleanLeft[p - 1] && !(s[p - 2] == '0' && s[p - 1] == '0');
        // cleanRight[p]: the characters from index p on have no two side-by-side ones.
        for (int p = n - 2; p >= 0; p--)
            cleanRight[p] = cleanRight[p + 1] && !(s[p] == '1' && s[p + 1] == '1');
        for (int p = 0; p <= n; p++) {
            if (p > 0 && p < n && s[p - 1] == '0' && s[p] == '1') continue;
            if (cleanLeft[p] && cleanRight[p]) return true;
        }
        return false;
    }
};
