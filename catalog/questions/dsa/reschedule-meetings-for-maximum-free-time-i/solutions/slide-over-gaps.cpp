#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFreeTime(int eventTime, int k, vector<int>& startTime, vector<int>& endTime) {
        int n = startTime.size();
        // gaps[i] is the free time just before meeting i; the last gap runs from the final meeting to the end.
        vector<long long> gaps(n + 1);
        gaps[0] = startTime[0];
        for (int i = 1; i < n; i++) gaps[i] = startTime[i] - endTime[i - 1];
        gaps[n] = eventTime - endTime[n - 1];
        long long window = 0;
        for (int i = 0; i <= k; i++) window += gaps[i];
        long long best = window;
        for (int i = k + 1; i <= n; i++) {
            window += gaps[i] - gaps[i - k - 1];
            best = max(best, window);
        }
        return (int)best;
    }
};
