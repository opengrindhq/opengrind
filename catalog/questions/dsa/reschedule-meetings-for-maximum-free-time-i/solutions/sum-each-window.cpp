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

        int best = 0;
        for (int first = 0; first <= n - k; first++) {
            int last = first + k;  // moving the k meetings between gaps first and last joins those gaps
            int total = 0;
            for (int i = first; i <= last; i++) total += gaps[i];
            best = max(best, total);
        }
        return best;
    }
};
