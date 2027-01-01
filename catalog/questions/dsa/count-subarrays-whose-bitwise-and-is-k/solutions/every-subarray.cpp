#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        long long total = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int acc = nums[start];
            for (int end = start; end < n; end++) {
                acc &= nums[end];
                if (acc == k) total++;
            }
        }
        return total;
    }
};
