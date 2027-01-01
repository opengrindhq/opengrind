#include <vector>
using namespace std;

class Solution {
public:
    bool hasTrailingZeros(vector<int>& nums) {
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int first = nums[i];
                int second = nums[j];
                int both = first | second;
                if (both % 2 == 0) return true;
            }
        }
        return false;
    }
};
