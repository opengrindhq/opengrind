#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeArray(vector<int>& nums) {
        vector<int> result = nums;
        sort(result.begin(), result.end());
        for (size_t i = 1; i + 1 < result.size(); i += 2) {
            swap(result[i], result[i + 1]);
        }
        return result;
    }
};
