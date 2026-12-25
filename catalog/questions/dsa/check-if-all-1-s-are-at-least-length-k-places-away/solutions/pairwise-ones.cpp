#include <vector>
using namespace std;

class Solution {
public:
    bool kLengthApart(vector<int>& nums, int k) {
        vector<int> ones;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == 1) {
                ones.push_back(i);
            }
        }
        for (int a = 0; a < (int)ones.size(); a++) {
            for (int b = a + 1; b < (int)ones.size(); b++) {
                int first = ones[a];
                int second = ones[b];
                // The gap: the boxes between these two 1s.
                int gap = second - first - 1;
                if (gap < k) {
                    return false;
                }
            }
        }
        return true;
    }
};
