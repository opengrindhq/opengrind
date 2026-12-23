#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int majorityElement(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int middle = (int)nums.size() / 2;
        return ordered[middle];
    }
};
