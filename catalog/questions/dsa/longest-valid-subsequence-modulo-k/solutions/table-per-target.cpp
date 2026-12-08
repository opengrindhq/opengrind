#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumLength(vector<int>& nums, int k) {
        int best = 0;
        for (int target = 0; target < k; target++) {
            // ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
            vector<int> ends(k, 0);
            for (int v : nums) {
                int m = v % k;
                int length = ends[((target - m) % k + k) % k] + 1;
                ends[m] = max(ends[m], length);
            }
            best = max(best, *max_element(ends.begin(), ends.end()));
        }
        return best;
    }
};
