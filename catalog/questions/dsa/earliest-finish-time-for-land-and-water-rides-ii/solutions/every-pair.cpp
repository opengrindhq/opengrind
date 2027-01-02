#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestFinish(vector<int>& landStart, vector<int>& landDuration, vector<int>& waterStart, vector<int>& waterDuration) {
        int best = INT_MAX;
        for (int i = 0; i < (int)landStart.size(); i++) {
            int landEnd = landStart[i] + landDuration[i];
            for (int j = 0; j < (int)waterStart.size(); j++) {
                int waterEnd = waterStart[j] + waterDuration[j];
                int waterBegin = max(landEnd, waterStart[j]);
                int landFirst = waterBegin + waterDuration[j];
                int landBegin = max(waterEnd, landStart[i]);
                int waterFirst = landBegin + landDuration[i];
                best = min(best, min(landFirst, waterFirst));
            }
        }
        return best;
    }
};
