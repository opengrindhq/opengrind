#include <vector>
using namespace std;

class Solution {
public:
    vector<int> replaceWithDepth(vector<int>& nodes) {
        vector<int> out = nodes;
        // Slots of the real nodes, in list order. Real node number k owns slots 2k + 1 and 2k + 2.
        vector<int> real;
        for (int slot = 0; slot < (int)nodes.size(); slot++) {
            if (nodes[slot] != -1) real.push_back(slot);
        }
        for (int pos : real) {
            vector<int> path = {pos};
            while (path.back() != 0) {
                path.push_back(real[(path.back() - 1) / 2]);
            }
            int depth = (int)path.size() - 1;
            out[pos] = depth;
        }
        return out;
    }
};
