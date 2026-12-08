#include <vector>
using namespace std;

class Solution {
public:
    int cheapestTripHome(vector<int>& startPos, vector<int>& homePos, vector<int>& rowCosts, vector<int>& colCosts) {
        return enteredCost(rowCosts, startPos[0], homePos[0]) + enteredCost(colCosts, startPos[1], homePos[1]);
    }

private:
    // Each line from the start toward the home is entered once. The start line itself is never entered.
    int enteredCost(const vector<int>& costs, int from, int to) {
        int total = 0;
        if (to > from) {
            for (int i = from + 1; i <= to; i++) total += costs[i];
        } else {
            for (int i = to; i < from; i++) total += costs[i];
        }
        return total;
    }
};
