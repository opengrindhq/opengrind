#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int findKthLargest(vector<int>& nums, int k) {
        vector<int> ordered(nums);
        sort(ordered.begin(), ordered.end(), greater<int>());
        return ordered[k - 1];
    }
};
