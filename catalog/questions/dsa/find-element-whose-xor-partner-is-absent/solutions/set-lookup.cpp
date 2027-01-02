#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findUnpaired(vector<int>& nums, int k) {
        unordered_set<int> present(nums.begin(), nums.end());
        for (int i = 0; i < (int)nums.size(); i++) {
            int partner = nums[i] ^ k;
            if (!present.count(partner)) return nums[i];
        }
        return -1;
    }
};
