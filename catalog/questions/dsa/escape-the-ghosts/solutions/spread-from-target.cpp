#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool escapeGhosts(vector<vector<int>>& ghosts, vector<int>& target) {
        set<pair<int, int>> starts;
        for (const vector<int>& ghost : ghosts) starts.insert({ghost[0], ghost[1]});
        vector<pair<int, int>> ring = {{target[0], target[1]}};  // the squares exactly `moves` moves from the target
        set<pair<int, int>> seen(ring.begin(), ring.end());
        int moves = 0;
        while (true) {
            // Look for a ghost first: one on the same ring as you is as close as you are.
            for (const auto& square : ring) {
                if (starts.count(square)) return false;
            }
            if (seen.count({0, 0})) return true;
            vector<pair<int, int>> nextRing;
            for (const auto& [x, y] : ring) {
                const pair<int, int> around[4] = {{x + 1, y}, {x - 1, y}, {x, y + 1}, {x, y - 1}};
                for (const auto& square : around) {
                    if (seen.insert(square).second) nextRing.push_back(square);
                }
            }
            ring = nextRing;
            moves++;
        }
    }
};
