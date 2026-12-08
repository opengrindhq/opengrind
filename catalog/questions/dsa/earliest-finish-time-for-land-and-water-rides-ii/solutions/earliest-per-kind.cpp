#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestFinish(vector<int>& landStart, vector<int>& landDuration, vector<int>& waterStart, vector<int>& waterDuration) {
        int landDone = INT_MAX, waterDone = INT_MAX;
        for (int i = 0; i < (int)landStart.size(); i++) landDone = min(landDone, landStart[i] + landDuration[i]);
        for (int j = 0; j < (int)waterStart.size(); j++) waterDone = min(waterDone, waterStart[j] + waterDuration[j]);
        int landFirst = INT_MAX, waterFirst = INT_MAX;
        for (int j = 0; j < (int)waterStart.size(); j++) landFirst = min(landFirst, max(landDone, waterStart[j]) + waterDuration[j]);
        for (int i = 0; i < (int)landStart.size(); i++) waterFirst = min(waterFirst, max(waterDone, landStart[i]) + landDuration[i]);
        return min(landFirst, waterFirst);
    }
};
