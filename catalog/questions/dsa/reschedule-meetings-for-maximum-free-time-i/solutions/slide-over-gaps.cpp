#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFreeTime(int eventTime, int k, vector<int>& startTime, vector<int>& endTime) {
        int n = startTime.size();
        vector<int> freeFrom = {0};  // gap i opens when meeting i - 1 ends; gap 0 opens with the event
        freeFrom.insert(freeFrom.end(), endTime.begin(), endTime.end());
        vector<int> freeTo = startTime;  // gap i closes when meeting i starts; gap n closes with the event
        freeTo.push_back(eventTime);
        vector<int> gaps;
        for (int i = 0; i <= n; i++) gaps.push_back(freeTo[i] - freeFrom[i]);

        int firstTotal = 0;
        for (int i = 0; i <= k; i++) firstTotal += gaps[i];
        int window = firstTotal;
        int best = firstTotal;
        for (int right = k + 1; right <= n; right++) {
            int out = right - k - 1;
            int entering = gaps[right];
            int leaving = gaps[out];
            window += entering - leaving;
            best = max(best, window);
        }
        return best;
    }
};
