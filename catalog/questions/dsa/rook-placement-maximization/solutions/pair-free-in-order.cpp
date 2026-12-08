#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> placeRooks(int n, vector<vector<int>>& rooks) {
        vector<bool> usedRow(n, false), usedCol(n, false);
        for (auto& rook : rooks) {
            usedRow[rook[0]] = true;
            usedCol[rook[1]] = true;
        }
        int k = n - (int)rooks.size();
        vector<vector<int>> res(k, vector<int>(2));
        int r = 0, c = 0;
        for (int i = 0; i < k; i++) {
            while (usedRow[r]) r++;
            while (usedCol[c]) c++;
            res[i] = {r, c};
            r++;
            c++;
        }
        return res;
    }
};
