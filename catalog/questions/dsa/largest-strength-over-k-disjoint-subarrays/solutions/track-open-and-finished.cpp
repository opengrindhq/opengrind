#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    long long maximumStrength(vector<int>& nums, int k) {
        const long long NEG = LLONG_MIN / 4;
        // finished[j]: the best total of j subarrays that have all ended.
        // stillOpen[j]: the best total when subarray j includes the current element.
        vector<long long> finished(k + 1, NEG), stillOpen(k + 1, NEG);
        finished[0] = 0;
        for (int x : nums) {
            // From k down to 1, so finished[j - 1] has not seen x yet.
            for (int j = k; j >= 1; j--) {
                long long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long long push = weight * x;
                long long extend = stillOpen[j];
                long long begin = finished[j - 1];
                long long start = max(extend, begin);
                if (start > NEG) stillOpen[j] = start + push;
                long long leaveOut = finished[j];
                finished[j] = max(leaveOut, stillOpen[j]);
            }
        }
        return finished[k];
    }
};
