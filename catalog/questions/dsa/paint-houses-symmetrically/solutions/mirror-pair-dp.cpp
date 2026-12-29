#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(int n, vector<vector<int>>& cost) {
        // The six ways to colour a pair: {colour of the left house, colour of the right house}, never the same.
        const int WAYS[6][2] = {{0, 1}, {0, 2}, {1, 0}, {1, 2}, {2, 0}, {2, 1}};
        // best[way]: the least total so far when the newest pair is coloured that way. Start with the outer pair.
        vector<long long> best(6);
        for (int way = 0; way < 6; way++) best[way] = cost[0][WAYS[way][0]] + cost[n - 1][WAYS[way][1]];
        for (int i = 1; i < n / 2; i++) {
            int j = n - 1 - i;
            vector<long long> previous = best;
            for (int way = 0; way < 6; way++) {
                int left = WAYS[way][0], right = WAYS[way][1];
                int paint = cost[i][left] + cost[j][right];
                // House i - 1 can't share house i's colour, and house j + 1 can't share house j's.
                long long cheapest = 1LL << 60;
                for (int w = 0; w < 6; w++)
                    if (WAYS[w][0] != left && WAYS[w][1] != right) cheapest = min(cheapest, previous[w]);
                long long total = paint + cheapest;
                best[way] = total;
            }
        }
        long long answer = *min_element(best.begin(), best.end());
        return answer;
    }
};
