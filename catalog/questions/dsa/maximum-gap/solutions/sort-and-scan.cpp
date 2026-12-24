#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumGap(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int best = 0;
        for (size_t i = 1; i < ordered.size(); i++) {
            int left = ordered[i - 1];
            int right = ordered[i];
            int gap = right - left;
            best = max(best, gap);
        }
        return best;
    }
};
