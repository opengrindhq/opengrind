#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestFinish(vector<int>& landStart, vector<int>& landDuration, vector<int>& waterStart, vector<int>& waterDuration) {
        int landDone = INT_MAX, waterDone = INT_MAX;  // the soonest any ride of each kind can end
        for (int i = 0; i < (int)landStart.size(); i++) {
            int landOpen = landStart[i];
            int landEnd = landOpen + landDuration[i];
            landDone = min(landDone, landEnd);
        }
        for (int j = 0; j < (int)waterStart.size(); j++) {
            int waterOpen = waterStart[j];
            int waterEnd = waterOpen + waterDuration[j];
            waterDone = min(waterDone, waterEnd);
        }

        int landFirst = INT_MAX, waterFirst = INT_MAX;  // the best finish for each order
        for (int j = 0; j < (int)waterStart.size(); j++) {
            int waterBegin = max(landDone, waterStart[j]);
            int waterFinish = waterBegin + waterDuration[j];
            landFirst = min(landFirst, waterFinish);
        }
        for (int i = 0; i < (int)landStart.size(); i++) {
            int landBegin = max(waterDone, landStart[i]);
            int landFinish = landBegin + landDuration[i];
            waterFirst = min(waterFirst, landFinish);
        }
        return min(landFirst, waterFirst);
    }
};
