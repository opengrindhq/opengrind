#include <vector>
using namespace std;

class Solution {
public:
    int hardestWorker(int n, vector<vector<int>>& logs) {
        int previous = 0, bestLength = -1, bestId = -1;
        for (auto& log : logs) {
            int employee = log[0], leaveTime = log[1];
            int length = leaveTime - previous;
            previous = leaveTime;
            if (length > bestLength || (length == bestLength && employee < bestId)) {
                bestLength = length;
                bestId = employee;
            }
        }
        return bestId;
    }
};
