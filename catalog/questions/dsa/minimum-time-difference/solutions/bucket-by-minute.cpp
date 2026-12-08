#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinDifference(vector<string>& timePoints) {
        vector<bool> seen(1440, false);
        for (const string& t : timePoints) {
            int minute = stoi(t.substr(0, 2)) * 60 + stoi(t.substr(3));
            if (seen[minute]) return 0;
            seen[minute] = true;
        }
        int first = -1;
        int previous = -1;
        int best = 1440;
        for (int m = 0; m < 1440; m++) {
            if (!seen[m]) continue;
            if (first < 0) {
                first = m;
            } else {
                best = min(best, m - previous);
            }
            previous = m;
        }
        return min(best, first + 1440 - previous);
    }
};
