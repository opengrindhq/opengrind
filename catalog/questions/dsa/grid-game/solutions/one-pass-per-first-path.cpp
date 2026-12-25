#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    long long gridGame(vector<vector<int>>& grid) {
        int n = grid[0].size();
        long long best = -1;
        for (int j = 0; j < n; j++) {
            vector<int> top = grid[0], bottom = grid[1];
            for (int c = 0; c <= j; c++) top[c] = 0;
            for (int c = j; c < n; c++) bottom[c] = 0;
            // One sweep finds the second robot's best turning column for this first path.
            long long prefix = 0, suffix = 0;
            for (int v : bottom) suffix += v;
            long long second = 0;
            for (int k = 0; k < n; k++) {
                prefix += top[k];
                long long total = prefix + suffix;
                second = max(second, total);
                suffix -= bottom[k];
            }
            if (best < 0 || second < best) best = second;
        }
        return best;
    }
};
