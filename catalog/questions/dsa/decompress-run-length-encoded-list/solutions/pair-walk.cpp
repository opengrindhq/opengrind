#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decompressRleList(vector<int>& nums) {
        vector<int> result;
        for (size_t i = 0; i + 1 < nums.size(); i += 2) {
            int freq = nums[i], val = nums[i + 1];
            for (int k = 0; k < freq; k++) result.push_back(val);
        }
        return result;
    }
};
