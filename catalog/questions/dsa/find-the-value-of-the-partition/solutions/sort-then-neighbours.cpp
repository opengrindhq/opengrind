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
            best = min(best, ordered[i] - ordered[i - 1]);
        }
        return best;
    }
};
