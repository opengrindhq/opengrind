#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalNetworkRank(int n, vector<vector<int>>& roads) {
        int best = 0;
        for (int x = 0; x < n; x++) {
            for (int y = x + 1; y < n; y++) {
                // Read the whole road list again. A road that touches both cities is still one road.
                int rank = 0;
                for (auto& road : roads) {
                    int a = road[0], b = road[1];
                    if (a == x || a == y || b == x || b == y) rank++;
                }
                best = max(best, rank);
            }
        }
        return best;
    }
};
