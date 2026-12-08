#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumOperations(vector<int>& nums, vector<int>& target) {
        long long total = 0, prev = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            long long d = (long long)target[i] - nums[i];
            total += llabs(d - prev);
            prev = d;
        }
        total += llabs(prev);
        return total / 2;
    }
};
