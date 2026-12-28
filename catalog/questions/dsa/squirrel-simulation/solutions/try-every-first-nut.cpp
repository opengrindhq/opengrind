#include <algorithm>
#include <climits>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minTotalMoves(int height, int width, vector<int>& squirrel, vector<int>& tree, vector<vector<int>>& nuts) {
        int best = INT_MAX;
        for (int first = 0; first < (int)nuts.size(); first++) {
            vector<int> moves;  // the moves spent on each nut when nuts[first] is collected first
            for (auto& other : nuts) {
                int toTree = abs(other[0] - tree[0]) + abs(other[1] - tree[1]);
                moves.push_back(2 * toTree);
            }
            vector<int>& nut = nuts[first];
            int walk = abs(nut[0] - squirrel[0]) + abs(nut[1] - squirrel[1]);
            int carry = abs(nut[0] - tree[0]) + abs(nut[1] - tree[1]);
            moves[first] = walk + carry;
            int total = accumulate(moves.begin(), moves.end(), 0);
            best = min(best, total);
        }
        return best;
    }
};
