#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& nums, int k) {
        int n = (int)nums.size();
        long long best = LLONG_MAX;
        // Bit i of `cuts` says whether to cut after position i, so counting up tries every way to cut.
        for (long long cuts = 0; cuts < 1LL << (n - 1); cuts++) {
            vector<vector<int>> pieces;
            vector<long long> prices;
            int start = 0;
            for (int end = 0; end < n; end++) {
                if (end == n - 1 || ((cuts >> end) & 1)) {
                    vector<int> piece(nums.begin() + start, nums.begin() + end + 1);
                    int repeated = 0;
                    for (int v : piece) {
                        if (count(piece.begin(), piece.end(), v) > 1) repeated++;
                    }
                    pieces.push_back(piece);
                    prices.push_back((long long)k + repeated);
                    start = end + 1;
                }
            }
            long long cost = 0;
            for (long long price : prices) cost += price;
            best = min(best, cost);
        }
        return (int)best;
    }
};
