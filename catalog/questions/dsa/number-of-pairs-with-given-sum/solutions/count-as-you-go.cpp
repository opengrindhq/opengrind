#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairsWithSum(vector<int>& nums, long long target) {
        unordered_map<long long, long long> seen; // value -> copies so far
        long long count = 0;
        for (int x : nums) {
            long long partner = target - x;
            // Each earlier copy of the partner makes one pair with this position.
            auto it = seen.find(partner);
            long long matches = it == seen.end() ? 0 : it->second;
            count += matches;
            // The value joins the table only after the lookup, so it never pairs with itself.
            seen[x] += 1;
        }
        return count;
    }
};
