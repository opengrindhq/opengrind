#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    long long gridGame(vector<vector<int>>& grid) {
        int n = grid[0].size();
        long long topRight = 0;
        for (int v : grid[0]) topRight += v;
        long long bottomLeft = 0;
        long long best = -1;
        for (int j = 0; j < n; j++) {
            topRight -= grid[0][j];
            long long second = max(topRight, bottomLeft);
            if (best < 0 || second < best) best = second;
            bottomLeft += grid[1][j];
        }
        return best;
    }
};
