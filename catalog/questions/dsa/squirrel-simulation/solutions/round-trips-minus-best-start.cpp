#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalMoves(int height, int width, vector<int>& squirrel, vector<int>& tree, vector<vector<int>>& nuts) {
        int total = 0;
        int best = INT_MAX;
        for (int i = 0; i < (int)nuts.size(); i++) {
            vector<int>& nut = nuts[i];
            int toTree = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1]);
            int roundTrip = 2 * toTree;
            total += roundTrip;
            // Going first swaps the trip out from the tree for the walk from the squirrel.
            int walk = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1]);
            int change = walk - toTree;
            best = min(best, change);
        }
        return total + best;
    }
};
