#include <algorithm>
#include <cstdlib>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPermutation(vector<int>& nums) {
        int n = nums.size();
        vector<int> perm(n);
        iota(perm.begin(), perm.end(), 0);
        int bestCost = -1;
        vector<int> bestPerm;
        // The orders come smallest first, so replacing the best only on a lower cost keeps the first of equals.
        do {
            int cost = 0;
            for (int i = 0; i < n; i++) cost += abs(perm[i] - nums[perm[(i + 1) % n]]);
            if (bestCost < 0 || cost < bestCost) {
                bestCost = cost;
                bestPerm = perm;
            }
        } while (next_permutation(perm.begin(), perm.end()));
        return bestPerm;
    }
};
