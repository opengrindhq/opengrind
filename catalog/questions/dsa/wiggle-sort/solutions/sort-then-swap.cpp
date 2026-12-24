#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> wiggleSort(vector<int>& nums) {
        vector<int> out = nums;
        sort(out.begin(), out.end());
        for (size_t i = 1; i + 1 < out.size(); i += 2) {
            int left = out[i], right = out[i + 1];
            out[i] = right;
            out[i + 1] = left;
        }
        return out;
    }
};
