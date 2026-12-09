#include <vector>
using namespace std;

class Solution {
public:
    int inorderSuccessor(vector<int>& val, vector<int>& left, vector<int>& right, vector<int>& parent, int node) {
        if (right[node] != -1) {
            int cur = right[node];
            while (left[cur] != -1) cur = left[cur];
            return cur;
        }
        // Climb while we come up from a right child; the first parent reached from its left child is next.
        int child = node, up = parent[node];
        while (up != -1 && right[up] == child) {
            child = up;
            up = parent[up];
        }
        return up;
    }
};
