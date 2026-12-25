#include <vector>
using namespace std;

class Solution {
    int depth(vector<int>& parent, int v) {
        int d = 0;
        while (parent[v] != -1) {
            v = parent[v];
            d++;
        }
        return d;
    }

public:
    int lowestCommonAncestor(vector<int>& parent, int p, int q) {
        int dp = depth(parent, p), dq = depth(parent, q);
        while (dp > dq) {
            p = parent[p];
            dp--;
        }
        while (dq > dp) {
            q = parent[q];
            dq--;
        }
        while (p != q) {
            p = parent[p];
            q = parent[q];
        }
        return p;
    }
};
