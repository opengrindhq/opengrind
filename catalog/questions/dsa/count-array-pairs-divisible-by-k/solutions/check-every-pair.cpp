#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& nums, int k) {
        int n = nums.size();
        long long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long product = (long long)nums[i] * nums[j];
                long long leftOver = product % k;
                if (leftOver == 0) total++;
            }
        }
        return total;
    }
};
