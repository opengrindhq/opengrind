#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums, int k, int dist) {
        // Piece 1 always starts at 0. The other k - 1 starts lie in one window of dist + 1 positions,
        // so each window needs the sum of its k - 1 cheapest costs.
        int n = nums.size();
        int size = n - 1;
        int need = k - 1;
        // Positions 1 to n - 1 in cost order. Each gets a fixed place, 1 for the cheapest.
        vector<int> order(size);
        for (int r = 0; r < size; r++) order[r] = r + 1;
        sort(order.begin(), order.end(), [&](int x, int y) {
            if (nums[x] != nums[y]) return nums[x] < nums[y];
            return x < y;
        });
        vector<int> place(n, 0);
        for (int r = 0; r < size; r++) place[order[r]] = r + 1;

        // A Fenwick tree over the places: for each block, how many of its positions are in the window, and their cost.
        vector<int> inside(size + 1, 0);
        vector<long long> worth(size + 1, 0);
        auto change = [&](int i, int sign) {
            for (int j = place[i]; j <= size; j += j & -j) {
                inside[j] += sign;
                worth[j] += (long long)sign * nums[i];
            }
        };

        int top = 1;  // the biggest power of two that is at most size
        while (top * 2 <= size) top *= 2;

        for (int i = 1; i <= dist; i++) change(i, 1);
        long long best = LLONG_MAX;
        for (int left = 1; left < n - dist; left++) {
            int right = left + dist;
            if (left > 1) {
                int gone = left - 1;
                change(gone, -1);
            }
            change(right, 1);
            // Walk down the tree to add up the cheapest `need` costs in the window.
            int pos = 0, missing = need;
            long long cost = 0;
            for (int step = top; step > 0; step /= 2) {
                int nxt = pos + step;
                if (nxt <= size && inside[nxt] <= missing) {
                    pos = nxt;
                    missing -= inside[nxt];
                    cost += worth[nxt];
                }
            }
            best = min(best, cost);
        }
        long long total = nums[0] + best;
        return total;
    }
};
