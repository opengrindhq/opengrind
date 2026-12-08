#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDominoRotations(vector<int>& tops, vector<int>& bottoms) {
        int best = -1;
        int candidates[2] = {tops[0], bottoms[0]};
        for (int x : candidates) {
            bool feasible = true;
            int topTurns = 0, bottomTurns = 0;
            for (size_t i = 0; i < tops.size(); i++) {
                if (tops[i] != x && bottoms[i] != x) {
                    feasible = false;
                    break;
                }
                if (tops[i] != x) topTurns++;
                if (bottoms[i] != x) bottomTurns++;
            }
            if (feasible) {
                int cost = min(topTurns, bottomTurns);
                if (best == -1 || cost < best) best = cost;
            }
        }
        return best;
    }
};
