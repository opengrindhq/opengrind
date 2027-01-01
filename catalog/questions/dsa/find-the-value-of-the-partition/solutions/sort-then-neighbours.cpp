#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findValueOfPartition(vector<int>& nums) {
        vector<int> ordered(nums);
        sort(ordered.begin(), ordered.end());
        int best = INT_MAX;
        for (size_t i = 1; i < ordered.size(); i++) {
            int low = ordered[i - 1];
            int high = ordered[i];
            int gap = high - low;
            best = min(best, gap);
        }
        return best;
    }
};
