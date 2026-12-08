#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFreeTime(int eventTime, vector<int>& startTime, vector<int>& endTime) {
        int n = startTime.size();
        vector<long long> length(n), freeTime(n + 1);
        for (int i = 0; i < n; i++) length[i] = endTime[i] - startTime[i];
        freeTime[0] = startTime[0];
        for (int j = 1; j < n; j++) freeTime[j] = startTime[j] - endTime[j - 1];
        freeTime[n] = eventTime - endTime[n - 1];
        long long best = *max_element(freeTime.begin(), freeTime.end());
        vector<int> bySize(n + 1);
        for (int j = 0; j <= n; j++) bySize[j] = j;
        sort(bySize.begin(), bySize.end(), [&](int a, int b) { return freeTime[a] > freeTime[b]; });
        for (int i = 0; i < n; i++) {
            best = max(best, freeTime[i] + freeTime[i + 1]);
            long long merged = freeTime[i] + freeTime[i + 1] + length[i];
            // The two largest stretches that are not beside meeting i.
            int first = -1, next = -1;
            for (int j : bySize) {
                if (j == i || j == i + 1) continue;
                if (first < 0) {
                    first = j;
                } else {
                    next = j;
                    break;
                }
            }
            if (first < 0 || freeTime[first] < length[i]) continue;
            long long top = freeTime[first];
            long long second = next < 0 ? 0 : freeTime[next];
            if (second >= length[i]) {
                best = max(best, max(merged, top));
            } else {
                best = max(best, max(merged, max(second, top - length[i])));
            }
        }
        return (int)best;
    }
};
