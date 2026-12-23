#include <vector>
using namespace std;

class Solution {
public:
    int removeStones(vector<vector<int>>& stones) {
        int n = (int)stones.size();
        vector<bool> seen(n, false);
        int removed = 0;
        for (int start = 0; start < n; start++) {
            if (seen[start]) {
                continue;
            }
            seen[start] = true;
            vector<int> group = {start};  // in the order found; it grows while we go through it
            for (int i = 0; i < (int)group.size(); i++) {
                int current = group[i];
                int x = stones[current][0], y = stones[current][1];
                for (int other = 0; other < n; other++) {
                    int row = stones[other][0], col = stones[other][1];
                    if (!seen[other] && (row == x || col == y)) {
                        seen[other] = true;
                        group.push_back(other);
                    }
                }
            }
            // Taken off last found first, every stone but the start still has its finder.
            removed += (int)group.size() - 1;
        }
        return removed;
    }
};
