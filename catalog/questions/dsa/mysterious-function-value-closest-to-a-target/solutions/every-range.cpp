#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int closestToTarget(vector<int>& arr, int target) {
        int best = abs(arr[0] - target);
        int n = static_cast<int>(arr.size());
        for (int end = 0; end < n; end++) {
            int value = arr[end];
            for (int start = end; start >= 0; start--) {
                value &= arr[start];  // the AND of the range from start to end
                int gap = abs(value - target);
                best = min(best, gap);
            }
        }
        return best;
    }
};
