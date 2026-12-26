#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    vector<vector<int>> buildMatrix(int k, vector<vector<int>>& rowConditions, vector<vector<int>>& colConditions) {
        vector<int> rows = orderOf(k, rowConditions);
        vector<int> cols = orderOf(k, colConditions);
        // A number never taken waits on another one never taken, so the rules loop.
        if ((int)rows.size() < k || (int)cols.size() < k) return {};
        vector<int> rowOf(k + 1), colOf(k + 1);
        for (int i = 0; i < k; i++) {
            rowOf[rows[i]] = i;
            colOf[cols[i]] = i;
        }
        vector<vector<int>> grid(k, vector<int>(k, 0));
        for (int v = 1; v <= k; v++) {
            int row = rowOf[v], col = colOf[v];
            grid[row][col] = v;
        }
        return grid;
    }

private:
    vector<int> orderOf(int k, vector<vector<int>>& conditions) {
        vector<vector<int>> after(k + 1);  // the numbers each one must come before
        vector<int> waiting(k + 1, 0);     // how many rules each number still waits on
        for (auto& rule : conditions) {
            after[rule[0]].push_back(rule[1]);
            waiting[rule[1]]++;
        }
        queue<int> ready;
        for (int v = 1; v <= k; v++) {
            if (waiting[v] == 0) ready.push(v);
        }
        vector<int> order;
        while (!ready.empty()) {
            int number = ready.front();
            ready.pop();
            order.push_back(number);
            for (int later : after[number]) {
                if (--waiting[later] == 0) ready.push(later);
            }
        }
        return order;
    }
};
