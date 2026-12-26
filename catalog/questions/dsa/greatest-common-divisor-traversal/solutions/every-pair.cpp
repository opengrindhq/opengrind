#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    bool canTraverseAllPairs(vector<int>& nums) {
        int n = nums.size();
        vector<bool> reached(n, false);
        reached[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int i = stack.back();
            stack.pop_back();
            for (int j = 0; j < n; j++) {
                if (!reached[j]) {
                    int shared = gcd(nums[i], nums[j]);
                    if (shared > 1) {
                        reached[j] = true;
                        stack.push_back(j);
                    }
                }
            }
        }
        for (bool r : reached) {
            if (!r) return false;
        }
        return true;
    }
};
