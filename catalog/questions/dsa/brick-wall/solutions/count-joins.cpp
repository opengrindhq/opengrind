#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int leastBricks(vector<vector<int>>& wall) {
        // Positions can pass 2^31, so the running total is a long long.
        unordered_map<long long, int> joins;  // position -> how many rows have a join there
        int best = 0;
        for (auto& row : wall) {
            long long position = 0;
            // The last brick ends at the wall's side, which is not a join.
            for (size_t i = 0; i + 1 < row.size(); i++) {
                int brick = row[i];
                position += brick;
                int count = ++joins[position];
                best = max(best, count);
            }
        }
        int crossed = (int)wall.size() - best;
        return crossed;
    }
};
