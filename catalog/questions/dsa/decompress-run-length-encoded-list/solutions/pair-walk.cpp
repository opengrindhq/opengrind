#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decompressRleList(vector<int>& nums) {
        vector<int> result;
        for (size_t i = 0; i + 1 < nums.size(); i += 2) {
            int count = nums[i], value = nums[i + 1];
            for (int k = 0; k < count; k++) result.push_back(value);
        }
        return result;
    }
};
