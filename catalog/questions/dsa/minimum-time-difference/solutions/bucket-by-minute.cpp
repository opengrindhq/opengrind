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
            // Two entries at the same minute give a gap of zero.
            if (seen[minute]) return 0;
            seen[minute] = true;
        }
        // Reading the flags from 0 to 1439 gives the times in order.
        vector<int> marked;
        for (int m = 0; m < 1440; m++) {
            if (seen[m]) marked.push_back(m);
        }
        // The gap across midnight, from the last marked minute back to the first.
        int wrap = marked.front() + 1440 - marked.back();
        int best = wrap;
        for (int i = 1; i < (int)marked.size(); i++) {
            int gap = marked[i] - marked[i - 1];
            best = min(best, gap);
        }
        return best;
    }
};
