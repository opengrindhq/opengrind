#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<int> values = nums;
        // Make values[i] as large as any moves can, then leave it alone and go on to the next.
        for (int i = 0; i < k; i++) {
            for (int j = i + 1; j < n; j++) {
                int upper = values[i], lower = values[j];
                // One move: values[i] takes every 1 of the pair, values[j] keeps the 1s that both had.
                values[i] = upper | lower;
                values[j] = upper & lower;
            }
        }
        long long total = 0;
        for (int i = 0; i < k; i++) {
            long long square = (long long)values[i] * values[i];
            total = (total + square) % MOD;
        }
        return (int)total;
    }
};
