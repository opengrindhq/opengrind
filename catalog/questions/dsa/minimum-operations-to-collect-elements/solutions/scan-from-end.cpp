#include <vector>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        unordered_set<int> needed;
        for (int v = 1; v <= k; v++) {
            needed.insert(v);
        }
        int ops = 0;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            int value = nums[i];
            ops++;
            needed.erase(value);
            if (needed.empty()) {
                return ops;
            }
        }
        return ops;
    }
};
