#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int x, int k) {
        int n = nums.size();
        // cost[start]: the fewest moves that make the block starting there equal.
        vector<long long> cost;
        for (int start = 0; start + x <= n; start++) {
            vector<int> block(nums.begin() + start, nums.begin() + start + x);
            sort(block.begin(), block.end());
            int median = block[(x - 1) / 2];
            long long moves = 0;
            for (int v : block) moves += abs(v - median);
            cost.push_back(moves);
        }

        // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
        const long long INF = 1LL << 62;
        vector<long long> best(n + 1, 0);
        for (int used = 1; used <= k; used++) {
            vector<long long> cur(n + 1, INF);
            for (int end = x; end <= n; end++) {
                int first = end - x;               // the newest block covers first..end - 1
                long long before = best[first];    // the other blocks fit in front of it
                long long take = before + cost[first];
                long long skip = cur[end - 1];     // number end - 1 is in no block
                cur[end] = min(take, skip);
            }
            best = cur;
        }
        return best[n];
    }
};
