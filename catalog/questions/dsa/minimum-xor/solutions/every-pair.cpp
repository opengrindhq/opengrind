#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minXor(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int value = nums[i] ^ nums[j];
                if (value < best) {
                    best = value;
                }
            }
        }
        return best;
    }
};
