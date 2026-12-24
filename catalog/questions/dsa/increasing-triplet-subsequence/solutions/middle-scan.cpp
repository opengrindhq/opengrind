#include <vector>
using namespace std;

class Solution {
public:
    bool increasingTriplet(vector<int>& nums) {
        int n = nums.size();
        for (int j = 1; j < n - 1; j++) {
            bool smallerBefore = false;
            for (int i = 0; i < j && !smallerBefore; i++) smallerBefore = nums[i] < nums[j];
            bool largerAfter = false;
            for (int k = j + 1; k < n && !largerAfter; k++) largerAfter = nums[k] > nums[j];
            if (smallerBefore && largerAfter) return true;
        }
        return false;
    }
};
