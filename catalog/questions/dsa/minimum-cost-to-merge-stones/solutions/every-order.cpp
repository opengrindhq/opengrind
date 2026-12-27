#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int mergeStones(vector<int>& stones, int k) {
        int n = stones.size();
        if ((n - 1) % (k - 1)) return -1;
        if (n == 1) return 0;
        int cheapest = INT_MAX;
        for (int start = 0; start + k <= n; start++) {  // the k neighbouring piles merged first
            int move = 0;
            for (int i = start; i < start + k; i++) move += stones[i];
            vector<int> row(stones.begin(), stones.begin() + start);
            row.push_back(move);
            row.insert(row.end(), stones.begin() + start + k, stones.end());
            int cost = move + mergeStones(row, k);
            if (cost < cheapest) cheapest = cost;
        }
        return cheapest;
    }
};
