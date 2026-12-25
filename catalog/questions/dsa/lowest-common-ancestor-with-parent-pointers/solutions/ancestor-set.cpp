#include <vector>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int lowestCommonAncestor(vector<int>& parent, int p, int q) {
        unordered_set<int> seen;
        while (p != -1) {
            seen.insert(p);
            p = parent[p];
        }
        while (!seen.count(q)) {
            q = parent[q];
        }
        return q;
    }
};
