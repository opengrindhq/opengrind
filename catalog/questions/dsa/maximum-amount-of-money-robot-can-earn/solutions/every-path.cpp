#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumAmount(vector<vector<int>>& coins) {
        best = INT_MIN;
        values.clear();
        walk(coins, 0, 0);
        return best;
    }

private:
    int best;
    vector<int> values;  // The numbers on this route so far.

    void walk(const vector<vector<int>>& coins, int i, int j) {
        int m = coins.size(), n = coins[0].size();
        values.push_back(coins[i][j]);
        if (i == m - 1 && j == n - 1) {
            vector<int> ordered = values;
            sort(ordered.begin(), ordered.end());
            int total = 0;
            for (int x : ordered) total += x;
            // Stop the two robbers who take the most.
            for (int k = 0; k < 2 && k < (int)ordered.size(); k++) {
                if (ordered[k] < 0) total -= ordered[k];
            }
            best = max(best, total);
        }
        if (i + 1 < m) walk(coins, i + 1, j);
        if (j + 1 < n) walk(coins, i, j + 1);
        values.pop_back();
    }
};
