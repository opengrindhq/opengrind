#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRequests(vector<int>& timestamps, int window) {
        vector<int> times = timestamps;
        sort(times.begin(), times.end());
        int left = 0, best = 0;
        for (int right = 0; right < (int)times.size(); right++) {
            int span = times[right] - times[left];
            while (span > window) {  // too far for times[left], and later times are farther still
                left++;
                span = times[right] - times[left];
            }
            int count = right - left + 1;
            best = max(best, count);
        }
        return best;
    }
};
