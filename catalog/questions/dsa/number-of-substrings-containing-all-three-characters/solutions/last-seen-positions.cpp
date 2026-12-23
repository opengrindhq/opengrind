#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int numberOfSubstrings(string s) {
        int last[3] = {-1, -1, -1};
        long long total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            char ch = s[i];
            last[ch - 'a'] = i;
            int earliest = min(last[0], min(last[1], last[2]));
            if (earliest >= 0) {
                int starts = earliest + 1;
                total += starts;
            }
        }
        return (int)total;
    }
};
