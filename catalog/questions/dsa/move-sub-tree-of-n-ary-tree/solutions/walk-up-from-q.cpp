#include <vector>
using namespace std;

class Solution {
public:
    vector<int> moveSubtree(vector<int>& parent, int p, int q) {
        vector<int> result = parent;
        bool inside = false;
        for (int node = q; node != -1; node = parent[node]) {
            if (node == p) {
                inside = true;
                break;
            }
        }
        if (!inside) {
            result[p] = q;
        } else {
            result[q] = parent[p];
            result[p] = q;
        }
        return result;
    }
};
