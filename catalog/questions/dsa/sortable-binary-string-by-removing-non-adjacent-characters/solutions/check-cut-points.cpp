#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSortable(string s) {
        int n = s.size();
        // cleanLeft[p]: no two 0s left of cut p are neighbours.
        vector<bool> cleanLeft(n + 1, true), cleanRight(n + 1, true);
        for (int p = 2; p <= n; p++)
            cleanLeft[p] = cleanLeft[p - 1] && !(s[p - 2] == '0' && s[p - 1] == '0');
        // cleanRight[p]: no two 1s right of cut p are neighbours.
        for (int p = n - 2; p >= 0; p--)
            cleanRight[p] = cleanRight[p + 1] && !(s[p] == '1' && s[p + 1] == '1');
        for (int p = 0; p <= n; p++) {
            bool zeroThenOne = p > 0 && p < n && s[p - 1] == '0' && s[p] == '1';
            if (zeroThenOne) continue;
            if (cleanLeft[p] && cleanRight[p]) return true;
        }
        return false;
    }
};
