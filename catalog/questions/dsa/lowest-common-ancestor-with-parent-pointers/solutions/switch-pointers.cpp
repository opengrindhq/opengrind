#include <vector>
using namespace std;

class Solution {
public:
    int lowestCommonAncestor(vector<int>& parent, int p, int q) {
        int a = p, b = q;
        while (a != b) {
            // After a move past the root, a pointer starts again at the other node, so both make the same two climbs.
            a = (a == -1) ? q : parent[a];
            b = (b == -1) ? p : parent[b];
        }
        return a;
    }
};
