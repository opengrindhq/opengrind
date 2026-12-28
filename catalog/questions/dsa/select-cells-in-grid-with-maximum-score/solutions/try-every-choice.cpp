#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
    vector<vector<int>> choices;  // each row's different values
    vector<bool> used = vector<bool>(101, false);

    // The best final sum when the rows before r have added up to total.
    int pick(int r, int total) {
        if (r == (int)choices.size()) return total;
        int best = -1;
        for (int v : choices[r]) {
            if (!used[v]) {
                used[v] = true;
                best = max(best, pick(r + 1, total + v));
                used[v] = false;
            }
        }
        if (best < 0) {  // every value of this row is taken, so the row gives nothing
            best = pick(r + 1, total);
        }
        return best;
    }

public:
    int maxScore(vector<vector<int>>& grid) {
        for (vector<int>& row : grid) {
            set<int> different(row.begin(), row.end());
            choices.push_back(vector<int>(different.begin(), different.end()));
        }
        return pick(0, 0);
    }
};
