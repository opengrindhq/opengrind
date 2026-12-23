#include <vector>
using namespace std;

class Solution {
public:
    int canCompleteCircuit(vector<int>& gas, vector<int>& cost) {
        int total = 0, tank = 0, start = 0;
        for (int i = 0; i < (int)gas.size(); i++) {
            int step = gas[i] - cost[i];
            total += step;
            int arrive = tank + step;  // fuel left on reaching the next stop
            if (arrive < 0) {
                // No stop from the old start up to here can begin the lap, so the next stop is the new candidate.
                start = i + 1;
                tank = 0;
            } else {
                tank = arrive;
            }
        }
        return total >= 0 ? start : -1;
    }
};
