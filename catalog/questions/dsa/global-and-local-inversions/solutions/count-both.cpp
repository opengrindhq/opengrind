#include <vector>
using namespace std;

class Solution {
public:
    bool isIdealPermutation(vector<int>& nums) {
        int n = (int)nums.size();
        long long globalCount = 0;
        long long localCount = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                if (nums[i] > nums[j]) {
                    globalCount++;
                    // A pair of neighbours belongs to both counts.
                    if (j == i + 1) {
                        localCount++;
                    }
                }
            }
        }
        return globalCount == localCount;
    }
};
