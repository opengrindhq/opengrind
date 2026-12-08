#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostClimbingStairs(vector<int>& cost) {
        int belowTwo = 0, belowOne = 0;
        for (int i = 2; i <= (int)cost.size(); i++) {
            // The cheapest total to reach step i comes from the step below it or the one below that.
            int next = min(belowOne + cost[i - 1], belowTwo + cost[i - 2]);
            belowTwo = belowOne;
            belowOne = next;
        }
        return belowOne;
    }
};
