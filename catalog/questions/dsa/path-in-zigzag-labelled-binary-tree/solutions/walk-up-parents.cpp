#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathInZigZagTree(int label) {
        vector<int> path = {label};
        int node = label;
        while (node > 1) {
            int row = 0;
            for (int v = node; v > 0; v >>= 1) row++;
            // Position of the node as if its row ran left to right.
            int normal = row % 2 == 1 ? node : (3 << (row - 1)) - 1 - node;
            int parent = normal / 2;
            // The parent's row may run right to left, so turn its position back into a label.
            if ((row - 1) % 2 == 0) parent = (3 << (row - 2)) - 1 - parent;
            node = parent;
            path.push_back(node);
        }
        reverse(path.begin(), path.end());
        return path;
    }
};
