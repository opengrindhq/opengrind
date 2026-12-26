#include <vector>
using namespace std;

class Solution {
public:
    long long minimumReplacement(vector<int>& nums) {
        long long ops = 0;
        long long limit = nums.back();
        for (int i = (int)nums.size() - 2; i >= 0; i--) {
            long long x = nums[i];
            if (x <= limit) {
                limit = x;
            } else {
                // The fewest pieces that each fit under the limit: x / limit, rounded up.
                long long parts = (x + limit - 1) / limit;
                long long cuts = parts - 1;
                ops += cuts;
                // Cut evenly, so the smallest piece is as large as it can be.
                limit = x / parts;
            }
        }
        return ops;
    }
};
