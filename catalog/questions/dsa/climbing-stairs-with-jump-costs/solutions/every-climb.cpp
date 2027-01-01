#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        vector<int> costs = {costOne, costTwo, costThree};
        int total = cheapestFrom(0, false, stairs, costs);  // from the ground, any jump may come first
        return total;
    }

private:
    // The least cost from this stair to the top. afterLong: the jump that landed here was long.
    int cheapestFrom(int stair, bool afterLong, int stairs, const vector<int>& costs) {
        if (stair >= stairs) return 0;
        vector<int> ways;
        for (int jump = 1; jump <= 3; jump++) {
            if (stair + jump > stairs) continue;  // it would overshoot the top
            if (jump > 1 && afterLong) continue;  // two long jumps in a row
            int rest = cheapestFrom(stair + jump, jump > 1, stairs, costs);
            ways.push_back(costs[jump - 1] + rest);
        }
        int answer = *min_element(ways.begin(), ways.end());
        return answer;
    }
};
