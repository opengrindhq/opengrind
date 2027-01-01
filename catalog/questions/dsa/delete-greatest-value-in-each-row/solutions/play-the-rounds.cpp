#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int deleteGreatestValue(vector<vector<int>>& grid) {
        // A value taken out becomes 0, which is smaller than every real value.
        vector<vector<int>> rows = grid;
        int n = rows[0].size();
        int total = 0;
        for (int turn = 1; turn <= n; turn++) {
            vector<int> taken;
            vector<int> spots;
            for (auto& row : rows) {
                int spot = max_element(row.begin(), row.end()) - row.begin();
                taken.push_back(row[spot]);
                spots.push_back(spot);
                row[spot] = 0;
            }
            int best = *max_element(taken.begin(), taken.end());
            total += best;
        }
        return total;
    }
};
