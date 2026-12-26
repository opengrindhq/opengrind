#include <vector>
using namespace std;

class Solution {
public:
    long long countPairsWithSum(vector<int>& nums, long long target) {
        long long count = 0;
        int n = nums.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int pairSum = nums[i] + nums[j];
                if (pairSum == target) {
                    count += 1;
                }
            }
        }
        return count;
    }
};
