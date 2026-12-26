#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
    void collect(const vector<int>& nums, vector<int>& evenGroup, vector<int>& oddGroup) {
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            if (i % 2 == 0) {
                evenGroup.push_back(nums[i]);
            } else {
                oddGroup.push_back(nums[i]);
            }
        }
    }

public:
    vector<int> sortEvenOdd(vector<int>& nums) {
        int n = nums.size();
        vector<int> evens, odds;
        collect(nums, evens, odds);
        vector<int> result(n);

        // Each group is sorted on its own, so the two never mix.
        sort(evens.begin(), evens.end());
        sort(odds.begin(), odds.end(), greater<int>());

        for (int i = 0; i < n; i++) {
            int k = i / 2;  // how many positions of the same group come before i
            result[i] = (i % 2 == 0) ? evens[k] : odds[k];
        }
        return result;
    }
};
