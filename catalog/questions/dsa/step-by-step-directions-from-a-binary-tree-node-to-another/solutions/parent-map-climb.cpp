#include <algorithm>
#include <deque>
#include <string>
#include <unordered_map>
#include <unordered_set>
using namespace std;

class Solution {
public:
    string getDirections(TreeNode* root, int startValue, int destValue) {
        unordered_map<int, int> parentOf;
        unordered_map<int, char> sideOf;
        deque<TreeNode*> queue = {root};
        while (!queue.empty()) {
            TreeNode* node = queue.front();
            queue.pop_front();
            if (node->left != nullptr) {
                parentOf[node->left->val] = node->val;
                sideOf[node->left->val] = 'L';
                queue.push_back(node->left);
            }
            if (node->right != nullptr) {
                parentOf[node->right->val] = node->val;
                sideOf[node->right->val] = 'R';
                queue.push_back(node->right);
            }
        }
        unordered_set<int> aboveStart = {startValue};
        int value = startValue;
        while (parentOf.count(value)) {
            value = parentOf[value];
            aboveStart.insert(value);
        }
        int lca = destValue;
        string down;
        while (!aboveStart.count(lca)) {
            down += sideOf[lca];
            lca = parentOf[lca];
        }
        int ups = 0;
        value = startValue;
        while (value != lca) {
            value = parentOf[value];
            ups++;
        }
        reverse(down.begin(), down.end());
        string walk = string(ups, 'U') + down;
        return walk;
    }
};
