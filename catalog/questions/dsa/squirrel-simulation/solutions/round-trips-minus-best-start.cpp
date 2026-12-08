#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalMoves(int height, int width, vector<int>& squirrel, vector<int>& tree, vector<vector<int>>& nuts) {
        int total = 0;
        int best = 1000000000;
        for (auto& nut : nuts) {
            int toTree = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1]);
            total += 2 * toTree;
            int change = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1]) - toTree;
            best = min(best, change);
        }
        return total + best;
    }
};
