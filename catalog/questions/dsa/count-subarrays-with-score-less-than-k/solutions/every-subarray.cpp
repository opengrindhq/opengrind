#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, long long k) {
        long long total = 0;
        for (int start = 0; start < (int)nums.size(); start++) {
            long long runSum = 0;
            for (int end = start; end < (int)nums.size(); end++) {
                runSum += nums[end];
                int length = end - start + 1;
                long long score = runSum * length;
                if (score < k) total++;
            }
        }
        return total;
    }
};
