#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxK(vector<int>& nums) {
        unordered_set<int> seen(nums.begin(), nums.end());
        int best = -1;
        for (int x : nums) {
            // Only positive values count as k, and each one needs its negative in the list.
            if (x > 0 && seen.count(-x) && x > best) best = x;
        }
        return best;
    }
};
