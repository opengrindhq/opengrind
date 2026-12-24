#include <vector>
using namespace std;

class Solution {
    int find(vector<int>& parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    bool reachesAll(int n, vector<vector<int>>& chosen, int own) {
        vector<int> parent(n + 1);
        for (int i = 0; i <= n; i++) parent[i] = i;
        int groups = n;
        for (auto& e : chosen) {
            if (e[0] == own || e[0] == 3) {
                int ru = find(parent, e[1]), rv = find(parent, e[2]);
                if (ru != rv) {
                    parent[ru] = rv;
                    groups--;
                }
            }
        }
        return groups == 1;
    }

public:
    int maxNumEdgesToRemove(int n, vector<vector<int>>& edges) {
        int m = edges.size();
        int fewest = -1;  // -1: no set has worked yet
        for (long long mask = 0; mask < (1LL << m); mask++) {
            vector<vector<int>> chosen;
            for (int i = 0; i < m; i++) {
                if ((mask >> i) & 1) chosen.push_back(edges[i]);
            }
            int size = chosen.size();
            if (fewest != -1 && size >= fewest) continue;
            bool aliceOk = reachesAll(n, chosen, 1);
            bool bobOk = reachesAll(n, chosen, 2);
            if (aliceOk && bobOk) fewest = size;
        }
        if (fewest == -1) return -1;
        return m - fewest;
    }
};
