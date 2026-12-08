#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairsWithSum(vector<int>& nums, long long target) {
        unordered_map<long long, long long> seen;
        long long count = 0;
        for (int x : nums) {
            // Earlier copies of the partner each make a pair with this position.
            auto it = seen.find(target - x);
            if (it != seen.end()) {
                count += it->second;
            }
            // Recorded after the lookup, so a value never pairs with itself.
            seen[x] += 1;
        }
        return count;
    }
};
