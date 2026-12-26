#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSwitchingSubarray(vector<int>& arr) {
        int n = arr.size();
        int best = 1;
        int left = 0;
        for (int right = 1; right < n; right++) {
            if (!(right - 2 >= left && arr[right] == arr[right - 2])) {
                left = right - 1;
            }
            int length = right - left + 1;
            best = max(best, length);
        }
        return best;
    }
};
