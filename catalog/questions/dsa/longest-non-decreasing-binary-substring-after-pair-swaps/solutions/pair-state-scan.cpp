#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestSortedSubstring(string s) {
        int x = 0, y = 0, best = 0;
        for (size_t i = 0; i < s.size(); i += 2) {
            if (s[i] == s[i + 1]) {
                if (s[i] == '0') {
                    x += 2;
                    y = 0;
                } else {
                    y = max(x, y) + 2;
                    x = 0;
                }
            } else {
                best = max(best, max(x, y) + 1);
                int nx = 1, ny = x + 2;
                x = nx;
                y = ny;
            }
            best = max(best, max(x, y));
        }
        return best;
    }
};
