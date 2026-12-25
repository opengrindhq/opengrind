#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int dominantIndex(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int largest = ordered[n - 1];
        int second = ordered[n - 2];
        int needed = 2 * second;
        if (largest < needed) return -1;
        return find(nums.begin(), nums.end(), largest) - nums.begin();
    }
};
