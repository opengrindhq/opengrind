#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, long long k) {
        long long total = 0, runSum = 0;
        int left = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            runSum += nums[right];
            while (runSum * (right - left + 1) >= k) {
                runSum -= nums[left];
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }
};
