#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rangeSum(vector<int>& nums, int n, int left, int right) {
        const long long MOD = 1000000007LL;
        vector<int> sums;
        for (int i = 0; i < n; i++) {
            int total = 0;
            for (int j = i; j < n; j++) {
                total += nums[j];
                sums.push_back(total);
            }
        }
        sort(sums.begin(), sums.end());
        long long answer = 0;
        for (int p = left - 1; p < right; p++) answer += sums[p];
        return (int)(answer % MOD);
    }
};
