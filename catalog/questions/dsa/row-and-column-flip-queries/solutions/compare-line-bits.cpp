#include <vector>
using namespace std;

class Solution {
public:
    vector<int> flipQueries(int m, int n, vector<vector<int>>& queries) {
        // 1 for a line flipped an odd number of times, 0 for any other. Slot 0 is unused.
        vector<int> rowBit(m + 1, 0), colBit(n + 1, 0);
        vector<int> out;
        for (auto& q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    rowBit[idx] ^= 1;
                } else {
                    colBit[idx] ^= 1;
                }
            } else {
                // A cell is 0 when its row bit equals its column bit.
                int zeros = 0;
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) zeros += colBit[c] == rowBit[idx];
                } else {
                    for (int r = 1; r <= m; r++) zeros += rowBit[r] == colBit[idx];
                }
                out.push_back(zeros);
            }
        }
        return out;
    }
};
