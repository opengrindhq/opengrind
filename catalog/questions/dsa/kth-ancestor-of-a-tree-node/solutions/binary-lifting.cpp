#include <vector>
using namespace std;

class TreeAncestor {
    // up[j][v] is the node 2^j steps above v, or -1 if the climb passes the root.
    vector<vector<int>> up;

public:
    TreeAncestor(int n, vector<int>& parent) {
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        up.assign(levels, vector<int>(n, -1));
        up[0] = parent;
        for (int j = 1; j < levels; j++) {
            const vector<int>& prev = up[j - 1];
            vector<int>& level = up[j];
            for (int v = 0; v < n; v++) {
                int mid = prev[v];  // halfway there
                level[v] = mid == -1 ? -1 : prev[mid];
            }
        }
    }

    int getKthAncestor(int node, int k) {
        for (int j = 0; k != 0 && node != -1; j++, k >>= 1) {
            int here = node, digit = k & 1;
            if (digit) node = up[j][here];
        }
        return node;
    }
};
