#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortAdjacentPairs(vector<int>& nums) {
        vector<int> result = nums;
        for (size_t i = 0; i + 1 < result.size(); i += 2) {
            if (result[i] > result[i + 1]) {
                swap(result[i], result[i + 1]);
            }
        }
        return result;
    }
};
