#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    long long gridGame(vector<vector<int>>& grid) {
        int n = grid[0].size();
        long long best = -1;
        for (int j = 0; j < n; j++) {
            // The first robot turns down at column j; zero every cell it walks on.
            vector<int> top = grid[0], bottom = grid[1];
            for (int c = 0; c <= j; c++) top[c] = 0;
            for (int c = j; c < n; c++) bottom[c] = 0;
            // Try every turning column for the second robot, adding up its route from scratch.
            long long second = 0;
            for (int k = 0; k < n; k++) {
                long long total = 0;
                for (int c = 0; c <= k; c++) total += top[c];
                for (int c = k; c < n; c++) total += bottom[c];
                second = max(second, total);
            }
            if (best < 0 || second < best) best = second;
        }
        return best;
    }
};
