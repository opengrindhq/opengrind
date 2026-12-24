#include <stack>
#include <utility>
using namespace std;

class Solution {
public:
    int deepestLeavesSum(TreeNode* root) {
        int answer = 0;
        int depth = 0;
        while (true) {
            int total = 0;
            bool found = false;
            stack<pair<TreeNode*, int>> stack;
            stack.push({root, 0});
            while (!stack.empty()) {
                auto [node, d] = stack.top();
                stack.pop();
                if (d == depth) {
                    total += node->val;
                    found = true;
                } else {
                    if (node->left) stack.push({node->left, d + 1});
                    if (node->right) stack.push({node->right, d + 1});
                }
            }
            if (!found) return answer;
            answer = total;
            depth++;
        }
    }
};
