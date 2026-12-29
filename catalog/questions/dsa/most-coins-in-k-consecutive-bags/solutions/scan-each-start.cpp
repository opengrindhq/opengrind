#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumCoins(vector<vector<int>>& coins, int k) {
        vector<long long> lefts = {1};
        for (auto& stretch : coins) {
            lefts.push_back(stretch[0]);
            lefts.push_back(max(1, stretch[1] - k + 1));
        }

        long long best = 0;
        for (long long left : lefts) {
            long long right = left + k - 1;
            vector<long long> held;  // held[j]: the coins this run takes from stretch j
            for (auto& stretch : coins) {
                long long start = stretch[0], end = stretch[1], count = stretch[2];
                long long shared = min(right, end) - max(left, start) + 1;
                held.push_back(count * max(0LL, shared));
            }
            long long total = accumulate(held.begin(), held.end(), 0LL);
            best = max(best, total);
        }
        return best;
    }
};
