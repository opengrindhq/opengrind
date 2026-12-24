#include <algorithm>
#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int equalSubstring(string s, string t, int maxCost) {
        int best = 0;
        for (int start = 0; start < (int)s.size(); start++) {
            int total = 0;
            for (int end = start; end < (int)s.size(); end++) {
                int cost = abs(s[end] - t[end]);
                total += cost;
                if (total > maxCost) break;
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
