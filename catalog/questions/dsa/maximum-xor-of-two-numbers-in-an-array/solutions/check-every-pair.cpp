#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaximumXor(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int value = nums[i] ^ nums[j];  // a 1 in every place where the two numbers differ
                best = max(best, value);
            }
        }
        return best;
    }
};
