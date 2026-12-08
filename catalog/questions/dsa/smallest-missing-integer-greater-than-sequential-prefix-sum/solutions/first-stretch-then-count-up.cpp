#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int missingInteger(vector<int>& nums) {
        int total = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] != nums[i - 1] + 1) {
                break;
            }
            total += nums[i];
        }
        unordered_set<int> present(nums.begin(), nums.end());
        int x = total;
        while (present.count(x)) {
            x++;
        }
        return x;
    }
};
