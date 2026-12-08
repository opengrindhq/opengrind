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
            while (times[right] - times[left] > window) left++;
            best = max(best, right - left + 1);
        }
        return best;
    }
};
