#include <vector>
using namespace std;

class Solution {
public:
    vector<int> wiggleSort(vector<int>& nums) {
        vector<int> out = nums;
        for (size_t i = 0; i + 1 < out.size(); i++) {
            int left = out[i], right = out[i + 1];
            bool valley = i % 2 == 0;
            if ((valley && left > right) || (!valley && left < right)) {
                out[i] = right;
                out[i + 1] = left;
            }
        }
        return out;
    }
};
