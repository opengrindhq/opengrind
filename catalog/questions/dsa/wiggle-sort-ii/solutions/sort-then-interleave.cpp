#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    void wiggleSort(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = (int)nums.size();
        int small = (n + 1) / 2 - 1;  // next value for an even position: the largest of the smaller half
        int large = n - 1;            // next value for an odd position: the largest of the larger half
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) nums[i] = ordered[small--];
            else nums[i] = ordered[large--];
        }
    }
};
