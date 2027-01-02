#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subarraySum(vector<int>& nums) {
        int n = nums.size();
        vector<int> prefix(n + 1, 0);  // prefix[j] is the sum of the first j values
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            int start = max(0, i - nums[i]);
            int windowSum = prefix[i + 1] - prefix[start];
            total += windowSum;
        }
        return total;
    }
};
