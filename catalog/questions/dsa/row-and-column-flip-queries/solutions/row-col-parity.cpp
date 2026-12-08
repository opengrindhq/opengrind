#include <vector>
using namespace std;

class Solution {
public:
    vector<int> flipQueries(int m, int n, vector<vector<int>>& queries) {
        vector<int> rowBit(m + 1, 0), colBit(n + 1, 0);
        int onesRows = 0, onesCols = 0;
        vector<int> out;
        for (auto& q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    rowBit[idx] ^= 1;
                    onesRows += rowBit[idx] ? 1 : -1;
                } else {
                    colBit[idx] ^= 1;
                    onesCols += colBit[idx] ? 1 : -1;
                }
            } else if (axis == 0) {
                out.push_back(rowBit[idx] == 0 ? n - onesCols : onesCols);
            } else {
                out.push_back(colBit[idx] == 0 ? m - onesRows : onesRows);
            }
        }
        return out;
    }
};
