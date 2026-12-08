#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int tallestBillboard(vector<int>& rods) {
        int total = 0;
        for (int rod : rods) total += rod;
        // best[g] = the tallest the shorter post can be when the posts differ by g (-1: not reachable)
        vector<int> best(total + 1, -1);
        best[0] = 0;
        for (int rod : rods) {
            vector<int> next = best;  // leaving this rod out keeps every state
            for (int gap = 0; gap <= total; gap++) {
                if (best[gap] < 0) continue;
                int shorter = best[gap];
                next[gap + rod] = max(next[gap + rod], shorter);  // the rod joins the taller post
                if (rod <= gap) {
                    next[gap - rod] = max(next[gap - rod], shorter + rod);
                } else {
                    next[rod - gap] = max(next[rod - gap], shorter + gap);
                }
            }
            best = next;
        }
        return best[0];
    }
};
