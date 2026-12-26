#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countNicePairs(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        // Only positions with equal keys, nums[i] - rev(nums[i]), pair up.
        vector<long long> keys;
        for (long long x : nums) {
            // Read the digits from the back, so leading zeros never appear.
            long long reversedX = 0, rest = x;
            while (rest > 0) {
                reversedX = reversedX * 10 + rest % 10;
                rest /= 10;
            }
            long long key = x - reversedX;
            keys.push_back(key);
        }

        unordered_map<long long, long long> counts;
        for (long long key : keys) counts[key]++;
        long long total = 0;
        for (auto& entry : counts) {
            long long size = entry.second;
            long long pairs = size * (size - 1) / 2;
            total = (total + pairs) % MOD;
        }
        return (int)total;
    }
};
