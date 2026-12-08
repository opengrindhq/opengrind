#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int makeConnected(int n, vector<vector<int>>& connections) {
        if ((int)connections.size() < n - 1) return -1;
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        int pieces = n;
        for (auto& edge : connections) {
            int ra = root(edge[0]), rb = root(edge[1]);
            if (ra != rb) {
                // Only a cable that joins two pieces lowers the count; a loop-closing cable is spare.
                parent[ra] = rb;
                pieces--;
            }
        }
        return pieces - 1;
    }
};
