#include <vector>
using namespace std;

class Solution {
public:
    int waysToSplit(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long long total = prefix[n];
        long long ways = 0;
        for (int a = 1; a < n - 1; a++) {
            for (int b = a + 1; b < n; b++) {
                long long left = prefix[a];
                long long mid = prefix[b] - prefix[a];
                long long right = total - prefix[b];
                if (left <= mid && mid <= right) {
                    ways++;
                }
            }
        }
        return (int)(ways % MOD);
    }
};
