#include <vector>
using namespace std;

class Solution {
public:
    int inorderSuccessor(vector<int>& val, vector<int>& left, vector<int>& right, vector<int>& parent, int node) {
        if (right[node] != -1) {
            // Right once, then left to the end: each node reached is smaller than the last.
            int cur = right[node], best = node;
            while (cur != -1) {
                best = cur;
                cur = left[cur];
            }
            return best;
        }
        // Nothing below on the right: climb to the first bigger value.
        int up = parent[node];
        while (up != -1 && val[up] < val[node]) up = parent[up];
        return up;
    }
};
