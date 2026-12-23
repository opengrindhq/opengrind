#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    void wiggleSort(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> ordered = nums;
        for (int end = n - 1; end > 0; end--) {
            for (int i = 0; i < end; i++) {
                if (ordered[i] > ordered[i + 1]) swap(ordered[i], ordered[i + 1]);
            }
        }
        int half = (n + 1) / 2;  // how many values the smaller half holds
        int small = half - 1;
        int large = n - 1;
        for (int i = 0; i < n; i++) {
            int pick = i % 2 == 0 ? small-- : large--;  // the place in the sorted copy to take from
            nums[i] = ordered[pick];
        }
    }
};
