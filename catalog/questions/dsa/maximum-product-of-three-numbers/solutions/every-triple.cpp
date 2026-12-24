#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumProduct(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MIN;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int product = nums[i] * nums[j] * nums[k];
                    best = max(best, product);
                }
            }
        }
        return best;
    }
};
