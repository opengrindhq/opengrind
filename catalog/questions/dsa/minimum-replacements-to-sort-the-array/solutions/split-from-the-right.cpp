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
                long long parts = (x + limit - 1) / limit;
                ops += parts - 1;
                limit = x / parts;
            }
        }
        return ops;
    }
};
