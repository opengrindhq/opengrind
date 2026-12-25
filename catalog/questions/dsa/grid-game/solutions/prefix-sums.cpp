#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    long long gridGame(vector<vector<int>>& grid) {
        const vector<int>& top = grid[0];
        const vector<int>& bottom = grid[1];
        int n = top.size();
        // The first robot drops from the top row to the bottom row at column j. The second robot then
        // gets the larger of: the top points right of j, or the bottom points left of j.
        long long topRight = 0;
        for (int v : top) topRight += v;
        long long bottomLeft = 0;
        long long best = -1;
        for (int j = 0; j < n; j++) {
            topRight -= top[j];
            long long second = max(topRight, bottomLeft);
            if (best < 0 || second < best) best = second;
            bottomLeft += bottom[j];
        }
        return best;
    }
};
