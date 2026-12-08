#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    vector<vector<int>> buildMatrix(int k, vector<vector<int>>& rowConditions, vector<vector<int>>& colConditions) {
        // Numbers that nothing must sit above come first; placing one frees the numbers it must sit above.
        auto topoOrder = [&](vector<vector<int>>& conditions) {
            vector<vector<int>> belowOf(k + 1);
            vector<int> waiting(k + 1, 0);
            for (auto& c : conditions) {
                belowOf[c[0]].push_back(c[1]);
                waiting[c[1]]++;
            }
            queue<int> ready;
            for (int v = 1; v <= k; v++) {
                if (waiting[v] == 0) ready.push(v);
            }
            vector<int> order;
            while (!ready.empty()) {
                int v = ready.front();
                ready.pop();
                order.push_back(v);
                for (int w : belowOf[v]) {
                    if (--waiting[w] == 0) ready.push(w);
                }
            }
            return order;
        };
        vector<int> rows = topoOrder(rowConditions);
        vector<int> cols = topoOrder(colConditions);
        if ((int)rows.size() < k || (int)cols.size() < k) return {};
        vector<int> rowOf(k + 1), colOf(k + 1);
        for (int i = 0; i < k; i++) {
            rowOf[rows[i]] = i;
            colOf[cols[i]] = i;
        }
        vector<vector<int>> grid(k, vector<int>(k, 0));
        for (int v = 1; v <= k; v++) grid[rowOf[v]][colOf[v]] = v;
        return grid;
    }
};
