#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countNicePairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        unordered_map<long long, long long> counts;
        for (long long x : nums) {
            // Digit reversal of x, leading zeros dropped.
            long long r = 0, t = x;
            while (t > 0) {
                r = r * 10 + t % 10;
                t /= 10;
            }
            counts[x - r]++;
        }
        long long total = 0;
        for (auto& entry : counts) {
            long long c = entry.second;
            total = (total + c * (c - 1) / 2) % MOD;
        }
        return (int)total;
    }
};
