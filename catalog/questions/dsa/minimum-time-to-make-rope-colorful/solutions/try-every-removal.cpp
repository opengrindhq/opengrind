#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(string colors, vector<int>& neededTime) {
        int n = (int)colors.size();
        int best = -1;  // -1 until a set fits
        // Each bit of mask says whether that balloon is taken off.
        for (long long mask = 0; mask < (1LL << n); mask++) {
            vector<int> taken;
            vector<char> kept;
            int cost = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    taken.push_back(i);
                    cost += neededTime[i];
                } else {
                    kept.push_back(colors[i]);
                }
            }
            bool fits = true;
            for (int k = 0; k + 1 < (int)kept.size(); k++) {
                if (kept[k] == kept[k + 1]) fits = false;
            }
            if (fits && (best == -1 || cost < best)) best = cost;
        }
        return best;
    }
};
