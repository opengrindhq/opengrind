#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxPower(string s) {
        int n = (int)s.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int end = start;
            while (end < n && s[end] == s[start]) {
                end++;
            }
            int length = end - start;
            best = max(best, length);
        }
        return best;
    }
};
