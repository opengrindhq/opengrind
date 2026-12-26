#include <vector>
using namespace std;

class Solution {
public:
    int inorderSuccessor(vector<int>& val, vector<int>& left, vector<int>& right, vector<int>& parent, int node) {
        int root = node;
        while (parent[root] != -1) root = parent[root];
        vector<int> stack;
        int cur = root;
        bool seen = false;
        while (!stack.empty() || cur != -1) {
            // Go as far left as possible, keeping the nodes passed on the way for later.
            while (cur != -1) {
                stack.push_back(cur);
                cur = left[cur];
            }
            int visited = stack.back();
            stack.pop_back();
            if (seen) return visited; // the first node visited after the given one
            seen = visited == node;
            cur = right[visited];
        }
        return -1;
    }
};
