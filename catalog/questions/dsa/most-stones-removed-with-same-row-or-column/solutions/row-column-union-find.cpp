#include <vector>
using namespace std;

class Solution {
public:
    int removeStones(vector<vector<int>>& stones) {
        // Rows use indices 0 to 10000; columns are shifted up by COLUMN_OFFSET.
        const int COLUMN_OFFSET = 10001;
        vector<int> parent(2 * COLUMN_OFFSET);
        for (int i = 0; i < (int)parent.size(); i++) {
            parent[i] = i;
        }
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<bool> touched(parent.size(), false);
        for (const auto& stone : stones) {
            int row = stone[0], col = COLUMN_OFFSET + stone[1];
            touched[row] = true;
            touched[col] = true;
            int a = find(row), b = find(col);
            if (a != b) {
                parent[a] = b;
            }
        }
        int groups = 0;
        for (int i = 0; i < (int)parent.size(); i++) {
            if (touched[i] && find(i) == i) {
                groups++;
            }
        }
        return (int)stones.size() - groups;
    }
};
