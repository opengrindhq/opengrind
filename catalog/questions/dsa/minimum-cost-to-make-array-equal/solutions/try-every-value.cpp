#include <cstdlib>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& nums, vector<int>& cost) {
        long long best = -1;
        unordered_set<int> targets(nums.begin(), nums.end());
        vector<long long> pieces(nums.size());
        for (int target : targets) {
            // What each position pays: its price for every step it is away from the target.
            long long total = 0;
            for (size_t i = 0; i < nums.size(); i++) {
                pieces[i] = (long long)cost[i] * abs(nums[i] - target);
                total += pieces[i];
            }
            if (best < 0 || total < best) {
                best = total;
            }
        }
        return best;
    }
};
