#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxK(vector<int>& nums) {
        unordered_set<int> seen(nums.begin(), nums.end());
        int best = -1;
        for (int x : nums) {
            int opposite = -x;
            // Only positive values count as k, and each one needs its opposite in the list.
            bool found = x > 0 && seen.count(opposite);
            if (found && x > best) best = x;
        }
        return best;
    }
};
