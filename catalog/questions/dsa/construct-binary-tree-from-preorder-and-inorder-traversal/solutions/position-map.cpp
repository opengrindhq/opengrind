#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& preorder, vector<int>& inorder) {
        struct Task {
            int lo;
            int hi;
            TreeNode* parent;
            bool isLeft;
        };
        unordered_map<int, int> position;
        for (int i = 0; i < (int)inorder.size(); i++) {
            position[inorder[i]] = i;
        }
        vector<Task> tasks = {{0, (int)inorder.size(), nullptr, false}};
        TreeNode* root = nullptr;
        size_t nextIndex = 0;
        while (!tasks.empty()) {
            Task task = tasks.back();
            tasks.pop_back();
            if (task.lo >= task.hi) {
                continue;
            }
            int value = preorder[nextIndex++];
            TreeNode* node = new TreeNode(value);
            int mid = position[value];
            if (task.parent == nullptr) {
                root = node;
            } else if (task.isLeft) {
                task.parent->left = node;
            } else {
                task.parent->right = node;
            }
            tasks.push_back({mid + 1, task.hi, node, false});
            tasks.push_back({task.lo, mid, node, true});
        }
        return root;
    }
};
