#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findLHS(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int best = 0;
        int left = 0;
        for (int right = 0; right < (int)ordered.size(); right++) {
            int high = ordered[right];
            while (high - ordered[left] > 1) {
                left++;
            }
            int low = ordered[left];
            int spread = high - low;
            int length = right - left + 1;
            if (spread == 1) {
                best = max(best, length);
            }
        }
        return best;
    }
};
