#include <vector>
using namespace std;

class Solution {
public:
    long long countFairPairs(vector<int>& nums, int lower, int upper) {
        long long total = 0;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long long pairSum = (long long)nums[i] + nums[j];
                if (lower <= pairSum && pairSum <= upper) {
                    total++;
                }
            }
        }
        return total;
    }
};
