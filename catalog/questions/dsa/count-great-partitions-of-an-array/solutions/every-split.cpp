#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        long long great = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            // Bit i of mask says whether nums[i] is in group one.
            vector<int> first, second;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) first.push_back(nums[i]);
                else second.push_back(nums[i]);
            }
            long long firstSum = 0, secondSum = 0;
            for (int v : first) firstSum += v;
            for (int v : second) secondSum += v;
            long long smaller = min(firstSum, secondSum);
            if (smaller >= k) great++;  // both groups reach k
        }
        return (int)(great % MOD);
    }
};
