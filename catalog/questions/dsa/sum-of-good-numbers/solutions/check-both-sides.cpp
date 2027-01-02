#include <vector>
using namespace std;

class Solution {
public:
    int sumOfGoodNumbers(vector<int>& nums, int k) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int before = i - k;
            int after = i + k;
            bool beforeOk = before < 0 || nums[i] > nums[before];
            bool afterOk = after >= n || nums[i] > nums[after];
            if (beforeOk && afterOk) total += nums[i];
        }
        return total;
    }
};
