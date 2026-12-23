#include <vector>
using namespace std;

class Solution {
public:
    int canCompleteCircuit(vector<int>& gas, vector<int>& cost) {
        int n = (int)gas.size();
        for (int start = 0; start < n; start++) {
            int tank = 0;
            bool finished = true;
            for (int k = 0; k < n; k++) {
                int i = (start + k) % n;
                tank += gas[i] - cost[i];
                if (tank < 0) {
                    finished = false;
                    break;
                }
            }
            if (finished) return start;
        }
        return -1;
    }
};
