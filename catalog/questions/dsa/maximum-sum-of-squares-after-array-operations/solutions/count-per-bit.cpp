#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<int> counts(30, 0);
        for (int x : nums)
            for (int b = 0; b < 30; b++)
                if (x >> b & 1) counts[b]++;
        vector<long long> leaving(n + 2, 0);
        long long value = 0;
        for (int b = 0; b < 30; b++) {
            if (counts[b] > 0) {
                value += 1LL << b;
                leaving[counts[b]] += 1LL << b;
            }
        }
        long long total = 0;
        for (int i = 1; i <= k; i++) {
            long long v = value % MOD;
            total = (total + v * v) % MOD;
            value -= leaving[i];
        }
        return (int)total;
    }
};
