#include <algorithm>
#include <climits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
    vector<long long> goal;  // goal[i]: what nums[i] has to be a multiple of, so far
    long long best;

    void place(const vector<int>& nums, const vector<int>& target, size_t done, long long moves) {
        if (done == target.size()) {
            best = min(best, moves);
            return;
        }
        for (size_t i = 0; i < nums.size(); i++) {
            long long value = nums[i];
            long long before = goal[i];
            // The smallest number that is a multiple of everything nums[i] has to serve.
            long long shared = before / gcd(before, (long long)target[done]) * target[done];
            long long extra = (shared - value % shared) % shared - (before - value % before) % before;
            long long reached = moves + extra;
            goal[i] = shared;
            place(nums, target, done + 1, reached);
            goal[i] = before;
        }
    }

public:
    int minimumIncrements(vector<int>& nums, vector<int>& target) {
        goal.assign(nums.size(), 1);
        best = LLONG_MAX;
        place(nums, target, 0, 0);
        return (int)best;
    }
};
