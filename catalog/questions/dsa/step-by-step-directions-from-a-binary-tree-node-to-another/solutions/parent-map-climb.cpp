#include <algorithm>
#include <deque>
#include <map>
#include <set>
#include <string>
using namespace std;

class Solution {
public:
    string getDirections(TreeNode* root, int startValue, int destValue) {
        map<int, int> parentOf;
        map<int, char> sideOf;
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
        set<int> aboveStart = {startValue};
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
        return string(ups, 'U') + down;
    }
};
