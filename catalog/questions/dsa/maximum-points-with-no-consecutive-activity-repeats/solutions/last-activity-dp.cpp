#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPoints(vector<vector<int>>& points) {
        int done[3] = {0, 0, 0};
        for (const auto& row : points) {
            int next[3];
            for (int j = 0; j < 3; j++) {
                int best = 0;
                for (int k = 0; k < 3; k++) if (k != j) best = max(best, done[k]);
                next[j] = row[j] + best;
            }
            for (int j = 0; j < 3; j++) done[j] = next[j];
        }
        return max(done[0], max(done[1], done[2]));
    }
};
