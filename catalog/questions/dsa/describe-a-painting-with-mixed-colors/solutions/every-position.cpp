#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<long long>> splitPainting(vector<vector<int>>& segments) {
        int lastEnd = 0;
        for (auto& s : segments) lastEnd = max(lastEnd, s[1]);
        vector<vector<long long>> painting;
        vector<int> before;  // the colors on the spot just to the left
        // Spot x is the stretch from x to x + 1. Ask every segment whether it covers it.
        for (int x = 1; x < lastEnd; x++) {
            vector<int> mixed;
            long long total = 0;
            for (auto& s : segments) {
                if (s[0] <= x && x < s[1]) {
                    mixed.push_back(s[2]);
                    total += s[2];
                }
            }
            if (!mixed.empty() && mixed == before) {
                painting.back()[1] = x + 1;  // the very same colors: the piece grows
            } else if (!mixed.empty()) {
                painting.push_back({x, x + 1, total});
            }
            before = mixed;
        }
        return painting;
    }
};
