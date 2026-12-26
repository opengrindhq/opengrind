#include <queue>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumJumps(vector<int>& forbidden, int a, int b, int x) {
        // Spots above this are never needed: every input value is at most 2000.
        const int limit = 6000;
        unordered_set<int> banned(forbidden.begin(), forbidden.end());
        // jumps[back][spot]: fewest jumps to land on spot, or -1. back is 1 when the last jump went backward.
        vector<vector<int>> jumps(2, vector<int>(limit + 1, -1));
        jumps[0][0] = 0;
        queue<pair<int, int>> pending;
        pending.push({0, 0});
        while (!pending.empty()) {
            auto [spot, back] = pending.front();
            pending.pop();
            int steps = jumps[back][spot];
            int nextSteps = steps + 1;
            int ahead = spot + a;
            int behind = spot - b;
            if (spot == x) {
                return steps;
            }
            if (ahead <= limit && !banned.count(ahead) && jumps[0][ahead] == -1) {
                jumps[0][ahead] = nextSteps;
                pending.push({ahead, 0});
            }
            if (back == 0 && behind >= 0 && !banned.count(behind) && jumps[1][behind] == -1) {
                jumps[1][behind] = nextSteps;
                pending.push({behind, 1});
            }
        }
        return -1;
    }
};
