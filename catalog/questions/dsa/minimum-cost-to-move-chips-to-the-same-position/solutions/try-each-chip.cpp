#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostToMoveChips(vector<int>& position) {
        int best = (int)position.size();
        for (int target : position) {
            int cost = 0;
            for (int p : position) {
                int distance = abs(p - target);
                int pay = distance % 2;  // moves of 2 are free, so only a leftover step is paid
                cost += pay;
            }
            best = min(best, cost);
        }
        return best;
    }
};
