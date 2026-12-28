#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long sumOfMaximums(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int largest = nums[start];
            for (int end = start; end < n; end++) {
                largest = max(largest, nums[end]);
                total += largest;
            }
        }
        return total;
    }
};
