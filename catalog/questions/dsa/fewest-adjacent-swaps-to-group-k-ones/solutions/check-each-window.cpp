#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int k) {
        // The one at position p has zeros.size() ones before it, so the other cells before it are zeros.
        vector<int> zeros;
        for (int p = 0; p < (int)nums.size(); p++) {
            if (nums[p] == 1) zeros.push_back(p - (int)zeros.size());
        }
        long long best = LLONG_MAX;
        for (int i = 0; i + k <= (int)zeros.size(); i++) {
            int level = zeros[i + k / 2];  // the middle one stays where it is
            long long cost = 0;
            for (int j = i; j < i + k; j++) {
                int gap = abs(zeros[j] - level);  // swaps this one needs
                cost += gap;
            }
            best = min(best, cost);
        }
        return best;
    }
};
