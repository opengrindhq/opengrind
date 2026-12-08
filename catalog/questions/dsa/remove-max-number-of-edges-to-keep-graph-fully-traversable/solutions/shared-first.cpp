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
        for (auto& e : edges) {
            if (e[0] == 3) {
                bool a = join(alice, e[1], e[2]);
                bool b = join(bob, e[1], e[2]);
                if (a) aliceGroups--;
                if (b) bobGroups--;
                if (a || b) kept++;
            }
        }
        for (auto& e : edges) {
            if (e[0] == 1 && join(alice, e[1], e[2])) {
                aliceGroups--;
                kept++;
            } else if (e[0] == 2 && join(bob, e[1], e[2])) {
                bobGroups--;
                kept++;
            }
        }
        if (aliceGroups != 1 || bobGroups != 1) return -1;
        return (int)edges.size() - kept;
    }
};
