#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualRowsAfterFlips(vector<vector<int>>& matrix) {
        int n = matrix[0].size();
        int best = 0;
        // Try every set of columns to flip: bit j of mask means column j is flipped.
        for (long long mask = 0; mask < (1LL << n); mask++) {
            vector<int> chosen;
            for (int j = 0; j < n; j++) {
                if (mask >> j & 1) chosen.push_back(j);
            }
            vector<vector<int>> flipped = matrix;
            for (vector<int>& row : flipped) {
                for (int j : chosen) row[j] ^= 1;
            }
            int constant = 0;
            for (const vector<int>& row : flipped) {
                if (count(row.begin(), row.end(), row[0]) == n) constant++;
            }
            best = max(best, constant);
        }
        return best;
    }
};
