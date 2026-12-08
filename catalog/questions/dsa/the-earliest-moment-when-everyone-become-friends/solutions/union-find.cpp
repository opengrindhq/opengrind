#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestAcquaintance(int n, vector<vector<int>>& logs) {
        sort(logs.begin(), logs.end());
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
        for (vector<int>& entry : logs) {
            int ra = root(entry[1]), rb = root(entry[2]);
            if (ra != rb) {
                parent[ra] = rb;
                if (--groups == 1) return entry[0];
            }
        }
        return -1;
    }
};
