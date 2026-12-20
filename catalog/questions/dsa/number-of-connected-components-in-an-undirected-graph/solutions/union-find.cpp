#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countComponents(int n, vector<vector<int>>& edges) {
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        int groups = n;
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            int ra = find(a), rb = find(b);
            if (ra != rb) {
                parent[ra] = rb;
                groups--;
            }
        }
        return groups;
    }
};
