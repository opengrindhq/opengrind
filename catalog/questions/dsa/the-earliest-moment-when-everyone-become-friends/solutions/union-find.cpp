#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestAcquaintance(int n, vector<vector<int>>& logs) {
        vector<vector<int>> ordered = logs;
        sort(ordered.begin(), ordered.end());
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        int groups = n;
        for (vector<int>& entry : ordered) {
            int rootA = root(entry[1]), rootB = root(entry[2]);
            if (rootA != rootB) {
                parent[rootA] = rootB;
                groups--;
                if (groups == 1) return entry[0];
            }
        }
        return -1;
    }
};
