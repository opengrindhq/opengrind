#include <array>
#include <queue>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumJumps(vector<int>& forbidden, int a, int b, int x) {
        const int limit = 6000;
        set<int> banned(forbidden.begin(), forbidden.end());
        vector<array<bool, 2>> seen(limit + 1, array<bool, 2>{false, false});
        queue<array<int, 3>> pending;
        seen[0][0] = true;
        pending.push({0, 0, 0});
        while (!pending.empty()) {
            array<int, 3> current = pending.front();
            pending.pop();
            int pos = current[0], cameBack = current[1], steps = current[2];
            if (pos == x) {
                return steps;
            }
            if (pos + a <= limit && !banned.count(pos + a) && !seen[pos + a][0]) {
                seen[pos + a][0] = true;
                pending.push({pos + a, 0, steps + 1});
            }
            if (!cameBack && pos - b >= 0 && !banned.count(pos - b) && !seen[pos - b][1]) {
                seen[pos - b][1] = true;
                pending.push({pos - b, 1, steps + 1});
            }
        }
        return -1;
    }
};
