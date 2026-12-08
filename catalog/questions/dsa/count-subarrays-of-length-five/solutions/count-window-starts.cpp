#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarrays(vector<int>& nums) {
        return max(0, (int)nums.size() - 4);
    }
};
