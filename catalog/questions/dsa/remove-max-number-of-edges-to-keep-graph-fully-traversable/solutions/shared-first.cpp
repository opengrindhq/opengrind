#include <vector>
using namespace std;

class Solution {
public:
    int find(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    bool join(vector<int>& parent, int a, int b) {
        int ra = find(parent, a), rb = find(parent, b);
        if (ra == rb) return false;
        parent[ra] = rb;
        return true;
    }

    int maxNumEdgesToRemove(int n, vector<vector<int>>& edges) {
        vector<int> alice(n + 1), bob(n + 1);
        for (int i = 0; i <= n; i++) {
            alice[i] = i;
            bob[i] = i;
        }
        int aliceGroups = n, bobGroups = n, kept = 0;
        // A shared edge that is kept serves both travellers, so shared edges go first.
        for (auto& e : edges) {
            int kind = e[0], u = e[1], v = e[2];
            if (kind == 3) {
                bool joinsAlice = join(alice, u, v);
                bool joinsBob = join(bob, u, v);
                if (joinsAlice) aliceGroups--;
                if (joinsBob) bobGroups--;
                if (joinsAlice || joinsBob) kept++;
            }
        }
        for (auto& e : edges) {
            int kind = e[0], u = e[1], v = e[2];
            if (kind == 1) {
                bool joinsAlice = join(alice, u, v);
                if (joinsAlice) {
                    aliceGroups--;
                    kept++;
                }
            } else if (kind == 2) {
                bool joinsBob = join(bob, u, v);
                if (joinsBob) {
                    bobGroups--;
                    kept++;
                }
            }
        }
        if (aliceGroups != 1 || bobGroups != 1) return -1;
        return (int)edges.size() - kept;
    }
};
