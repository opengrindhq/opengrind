#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortEvenOdd(vector<int>& nums) {
        vector<int> evens, odds;
        for (size_t i = 0; i < nums.size(); i++) {
            (i % 2 == 0 ? evens : odds).push_back(nums[i]);
        }
        sort(evens.begin(), evens.end());
        sort(odds.begin(), odds.end(), greater<int>());
        vector<int> result(nums.size());
        for (size_t i = 0; i < nums.size(); i++) {
            result[i] = (i % 2 == 0) ? evens[i / 2] : odds[i / 2];
        }
        return result;
    }
};
