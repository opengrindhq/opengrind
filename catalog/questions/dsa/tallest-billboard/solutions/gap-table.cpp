#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int tallestBillboard(vector<int>& rods) {
        int total = 0;
        for (int rod : rods) total += rod;
        // best[gap] = the tallest the shorter post can be when the posts differ by gap (-1: not reached)
        vector<int> best(total + 1, -1);
        best[0] = 0;
        for (int rod : rods) {
            vector<int> nxt = best;  // leaving this rod out keeps every entry
            for (int gap = 0; gap <= total; gap++) {
                int shorter = best[gap];
                if (shorter < 0) continue;
                // the rod joins the taller post: the gap grows, the shorter post stays
                int wider = gap + rod;
                nxt[wider] = max(nxt[wider], shorter);
                // the rod joins the shorter post; if that passes the taller one, the posts swap roles
                int newGap, newShorter;
                if (rod <= gap) {
                    newGap = gap - rod;
                    newShorter = shorter + rod;
                } else {
                    newGap = rod - gap;
                    newShorter = shorter + gap;
                }
                nxt[newGap] = max(nxt[newGap], newShorter);
            }
            best = nxt;
        }
        return best[0];
    }
};
