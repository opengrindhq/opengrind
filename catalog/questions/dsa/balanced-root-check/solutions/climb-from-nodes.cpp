#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool equalSideHeights(vector<int>& values) {
        if (values[0] == -1) return true;
        vector<int> parent(values.size(), -1);
        vector<int> order = {0};
        size_t head = 0;
        int nxt = 1;
        while (head < order.size()) {
            int node = order[head++];
            for (int entry = nxt; entry <= nxt + 1; entry++) {
                if (values[entry] != -1) {
                    parent[entry] = node;
                    order.push_back(entry);
                }
            }
            nxt += 2;
        }

        int leftHeight = 0, rightHeight = 0;
        for (size_t k = 1; k < order.size(); k++) {
            int bottom = order[k];
            int top = bottom;
            int depth = 1;
            while (parent[top] != 0) {
                top = parent[top];
                depth++;
            }
            if (top == 1) leftHeight = max(leftHeight, depth);
            else rightHeight = max(rightHeight, depth);
        }
        return leftHeight == rightHeight;
    }
};
