#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> buildMatrix(int k, vector<vector<int>>& rowConditions, vector<vector<int>>& colConditions) {
        vector<int> rows = orderOf(k, rowConditions);
        vector<int> cols = orderOf(k, colConditions);
        if (rows.empty() || cols.empty()) return {};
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
        vector<bool> taken(k + 1, false);
        vector<int> order;
        for (int round = 0; round < k; round++) {
            // Read every rule again: a number waits while one that must come before it is not taken.
            vector<bool> waits(k + 1, false);
            for (auto& rule : conditions) {
                if (!taken[rule[0]]) waits[rule[1]] = true;
            }
            int number = 1;
            while (number <= k && (taken[number] || waits[number])) number++;
            if (number > k) return {};  // every number left waits, so the rules loop
            taken[number] = true;
            order.push_back(number);
        }
        return order;
    }
};
