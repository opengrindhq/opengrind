#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> getResults(vector<vector<int>>& queries) {
        vector<int> obstacles;
        vector<bool> results;
        for (auto& query : queries) {
            if (query[0] == 1) {
                obstacles.insert(lower_bound(obstacles.begin(), obstacles.end(), query[1]), query[1]);
                continue;
            }
            int x = query[1], block = query[2];
            // Each piece is where it starts, where it ends and its length.
            vector<vector<int>> pieces;
            int start = 0;
            for (int spot : obstacles) {
                if (spot >= x) break;
                pieces.push_back({start, spot, spot - start});
                start = spot;
            }
            pieces.push_back({start, x, x - start});
            int widest = 0;
            for (auto& piece : pieces) widest = max(widest, piece[2]);
            bool fits = widest >= block;
            results.push_back(fits);
        }
        return results;
    }
};
