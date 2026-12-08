#include <string>
#include <vector>
using namespace std;

class Solution {
    vector<int> parent;
    int count = 0;

    int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    void join(int a, int b) {
        int ra = find(a), rb = find(b);
        if (ra != rb) {
            parent[ra] = rb;
            count--;
        }
    }

public:
    int regionsBySlashes(vector<string>& grid) {
        const int TOP = 0, RIGHT = 1, BOTTOM = 2, LEFT = 3;
        int n = grid.size();
        parent.resize(4 * n * n);
        for (int x = 0; x < 4 * n * n; x++) parent[x] = x;
        count = 4 * n * n;
        auto tri = [n](int i, int j, int side) { return 4 * (i * n + j) + side; };
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                char c = grid[i][j];
                if (c == '/') {
                    join(tri(i, j, TOP), tri(i, j, LEFT));
                    join(tri(i, j, BOTTOM), tri(i, j, RIGHT));
                } else if (c == '\\') {
                    join(tri(i, j, TOP), tri(i, j, RIGHT));
                    join(tri(i, j, LEFT), tri(i, j, BOTTOM));
                } else {
                    join(tri(i, j, TOP), tri(i, j, RIGHT));
                    join(tri(i, j, TOP), tri(i, j, BOTTOM));
                    join(tri(i, j, TOP), tri(i, j, LEFT));
                }
                if (j + 1 < n) join(tri(i, j, RIGHT), tri(i, j + 1, LEFT));
                if (i + 1 < n) join(tri(i, j, BOTTOM), tri(i + 1, j, TOP));
            }
        }
        return count;
    }
};
