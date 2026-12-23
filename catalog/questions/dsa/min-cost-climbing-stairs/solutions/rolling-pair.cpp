#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostClimbingStairs(vector<int>& cost) {
        // The least paid to stand two steps below and one step below the step being worked out.
        int belowTwo = 0, belowOne = 0;
        for (int i = 2; i <= (int)cost.size(); i++) {
            int fromOne = belowOne + cost[i - 1];
            int fromTwo = belowTwo + cost[i - 2];
            int total = min(fromOne, fromTwo);
            belowTwo = belowOne;
            belowOne = total;
        }
        return belowOne;
    }
};
