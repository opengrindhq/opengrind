#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    vector<int> cheapest, picks;
    int best = INT_MAX;

    void pick(vector<vector<int>>& cost, int i, int paid) {
        int cols = cheapest.size();
        if (i == (int)cost.size()) {
            // a second-group point that nobody picked takes its own cheapest link
            int extra = 0;
            for (int j = 0; j < cols; j++) {
                if (find(picks.begin(), picks.end(), j) == picks.end()) extra += cheapest[j];
            }
            int total = paid + extra;
            best = min(best, total);
            return;
        }
        for (int j = 0; j < cols; j++) {
            picks[i] = j;
            pick(cost, i + 1, paid + cost[i][j]);
        }
    }

public:
    int connectTwoGroups(vector<vector<int>>& cost) {
        // cheapest[j]: the least price of any link to second-group point j
        cheapest = cost[0];
        for (const auto& row : cost) {
            for (int j = 0; j < (int)row.size(); j++) cheapest[j] = min(cheapest[j], row[j]);
        }
        picks.assign(cost.size(), 0);
        best = INT_MAX;
        pick(cost, 0, 0);
        return best;
    }
};
