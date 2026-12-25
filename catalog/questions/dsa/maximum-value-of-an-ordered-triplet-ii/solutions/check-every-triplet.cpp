#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTripletValue(vector<int>& nums) {
        long long best = 0;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    long long value = (long long)(nums[i] - nums[j]) * nums[k];
                    best = max(best, value);
                }
            }
        }
        return best;
    }
};
