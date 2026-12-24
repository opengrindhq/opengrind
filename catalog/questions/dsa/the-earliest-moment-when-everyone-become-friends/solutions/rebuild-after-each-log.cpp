#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestAcquaintance(int n, vector<vector<int>>& logs) {
        vector<vector<int>> ordered = logs;
        sort(ordered.begin(), ordered.end());
        for (int end = 0; end < (int)ordered.size(); end++) {
            vector<int> parent(n);
            for (int i = 0; i < n; i++) parent[i] = i;
            int groups = n;
            for (int k = 0; k <= end; k++) {
                int rootA = root(parent, ordered[k][1]), rootB = root(parent, ordered[k][2]);
                if (rootA != rootB) {
                    parent[rootA] = rootB;
                    groups--;
                }
            }
            if (groups == 1) return ordered[end][0];
        }
        return -1;
    }

private:
    int root(const vector<int>& parent, int x) {
        while (parent[x] != x) x = parent[x];
        return x;
    }
};
