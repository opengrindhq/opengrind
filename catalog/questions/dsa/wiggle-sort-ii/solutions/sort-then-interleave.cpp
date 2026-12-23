#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void wiggleSort(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = (int)nums.size();
        int half = (n + 1) / 2;  // how many values the smaller half holds
        int small = half - 1;    // next value for an even position: the largest of the smaller half
        int large = n - 1;       // next value for an odd position: the largest of the larger half
        for (int i = 0; i < n; i++) {
            int pick = i % 2 == 0 ? small-- : large--;  // the place in the sorted copy to take from
            nums[i] = ordered[pick];
        }
    }
};
