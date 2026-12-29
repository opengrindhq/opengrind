#include <queue>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(int target, int maxDoubles) {
        // dist[used][value] is the fewest moves to show value after that many doublings.
        vector<unordered_map<int, int>> dist(maxDoubles + 1);
        dist[0][1] = 0;
        queue<pair<int, int>> waiting;
        waiting.push({1, 0});
        while (!waiting.empty()) {
            auto [value, used] = waiting.front();
            waiting.pop();
            int moves = dist[used][value];
            if (value == target) return moves;
            int added = value + 1;
            long long doubled = 2LL * value;
            if (added <= target && !dist[used].count(added)) {
                dist[used][added] = moves + 1;
                waiting.push({added, used});
            }
            if (used < maxDoubles && doubled <= target && !dist[used + 1].count((int)doubled)) {
                dist[used + 1][(int)doubled] = moves + 1;
                waiting.push({(int)doubled, used + 1});
            }
        }
        return -1;
    }
};
