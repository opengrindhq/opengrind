#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestFinish(vector<int>& landStart, vector<int>& landDuration, vector<int>& waterStart, vector<int>& waterDuration) {
        int landDone = INT_MAX, waterDone = INT_MAX;  // the soonest any ride of each kind can end
        for (int i = 0; i < (int)landStart.size(); i++) {
            int begin = landStart[i];
            int end = begin + landDuration[i];
            landDone = min(landDone, end);
        }
        for (int j = 0; j < (int)waterStart.size(); j++) {
            int begin = waterStart[j];
            int end = begin + waterDuration[j];
            waterDone = min(waterDone, end);
        }

        int landFirst = INT_MAX, waterFirst = INT_MAX;  // the best finish for each order
        for (int j = 0; j < (int)waterStart.size(); j++) {
            int begin = max(landDone, waterStart[j]);
            int end = begin + waterDuration[j];
            landFirst = min(landFirst, end);
        }
        for (int i = 0; i < (int)landStart.size(); i++) {
            int begin = max(waterDone, landStart[i]);
            int end = begin + landDuration[i];
            waterFirst = min(waterFirst, end);
        }
        return min(landFirst, waterFirst);
    }
};
