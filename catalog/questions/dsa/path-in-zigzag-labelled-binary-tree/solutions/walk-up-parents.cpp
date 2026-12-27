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
            // Row r runs from 2^(r-1) to 2^r - 1, so its two ends add up to 3 * 2^(r-1) - 1.
            int ends = (3 << (row - 1)) - 1;
            int endsAbove = (3 << (row - 2)) - 1;
            // The number this spot would have if every row ran left to right.
            int plain = row % 2 == 1 ? node : ends - node;
            int above = plain / 2;
            // The row above may run right to left, so turn the plain number back into a label.
            int parent = (row - 1) % 2 == 1 ? above : endsAbove - above;
            node = parent;
            path.push_back(node);
        }
        reverse(path.begin(), path.end());
        return path;
    }
};
