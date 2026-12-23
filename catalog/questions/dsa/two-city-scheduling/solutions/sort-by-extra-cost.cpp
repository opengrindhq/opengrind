#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int twoCitySchedCost(vector<vector<int>>& costs) {
        int n = costs.size() / 2;
        // Start with everyone in city B, and note what moving each candidate to city A would add.
        int all_in_b = 0;
        vector<int> extra;
        for (auto& cost : costs) {
            int a = cost[0], b = cost[1];
            all_in_b += b;
            extra.push_back(a - b);
        }
        // Then make the n cheapest moves.
        vector<int> cheapest = extra;
        sort(cheapest.begin(), cheapest.end());
        int total = all_in_b;
        for (int i = 0; i < n; ++i) {
            int move = cheapest[i];
            total += move;
        }
        return total;
    }
};
