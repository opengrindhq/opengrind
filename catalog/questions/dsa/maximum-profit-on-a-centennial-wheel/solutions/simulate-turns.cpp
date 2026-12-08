#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperationsMaxProfit(vector<int>& customers, int boardingCost, int runningCost) {
        long long waiting = 0, boarded = 0, turns = 0, bestProfit = 0;
        int bestTurns = -1;
        size_t i = 0;
        while (i < customers.size() || waiting > 0) {
            if (i < customers.size()) waiting += customers[i];
            i++;
            long long boarding = min(waiting, 4LL);
            waiting -= boarding;
            boarded += boarding;
            turns++;
            long long profit = boarded * boardingCost - turns * runningCost;
            if (profit > bestProfit) {
                bestProfit = profit;
                bestTurns = (int)turns;
            }
        }
        return bestTurns;
    }
};
