#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minIncrements(vector<int>& values) {
        int finals[3], costs[3];
        for (int r = 0; r < 3; r++) {
            finals[r] = values[0] + r;
            costs[r] = r;
        }
        for (size_t i = 1; i < values.size(); i++) {
            int x = values[i];
            int newFinals[3], newCosts[3];
            for (int r = 0; r < 3; r++) {
                int best = 1000000000;
                for (int s = 0; s < 3; s++) {
                    if (finals[s] != x + r) best = min(best, costs[s]);
                }
                newFinals[r] = x + r;
                newCosts[r] = best + r;
            }
            for (int r = 0; r < 3; r++) {
                finals[r] = newFinals[r];
                costs[r] = newCosts[r];
            }
        }
        return min(costs[0], min(costs[1], costs[2]));
    }
};
