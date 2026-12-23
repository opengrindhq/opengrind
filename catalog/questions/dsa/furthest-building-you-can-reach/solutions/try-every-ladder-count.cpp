#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int furthestBuilding(vector<int>& heights, int bricks, int ladders) {
        // most[j]: the most bricks left after the climbs so far, having used exactly j ladders. -1 means impossible.
        vector<int> most(ladders + 1, -1);
        most[0] = bricks;
        for (int i = 0; i + 1 < (int)heights.size(); i++) {
            int climb = heights[i + 1] - heights[i];
            vector<int> nxt(ladders + 1, -1);
            for (int used = 0; used <= ladders; used++) {
                int left = most[used];
                if (left < 0) continue;
                if (climb <= 0) {
                    nxt[used] = max(nxt[used], left);
                    continue;
                }
                if (left >= climb) nxt[used] = max(nxt[used], left - climb);
                if (used < ladders) nxt[used + 1] = max(nxt[used + 1], left);
            }
            if (*max_element(nxt.begin(), nxt.end()) < 0) return i;
            most = nxt;
        }
        return (int)heights.size() - 1;
    }
};
