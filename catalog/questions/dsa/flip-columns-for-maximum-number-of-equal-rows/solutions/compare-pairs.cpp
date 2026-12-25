#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualRowsAfterFlips(vector<vector<int>>& matrix) {
        int n = matrix[0].size();
        int best = 0;
        vector<int> flips_a(n), flips_b(n);
        for (const vector<int>& a : matrix) {
            // The columns to flip so that every cell of a equals its first cell.
            for (int j = 0; j < n; j++) flips_a[j] = a[j] ^ a[0];
            int count = 0;
            for (const vector<int>& b : matrix) {
                for (int j = 0; j < n; j++) flips_b[j] = b[j] ^ b[0];
                if (flips_a == flips_b) count++;
            }
            best = max(best, count);
        }
        return best;
    }
};
