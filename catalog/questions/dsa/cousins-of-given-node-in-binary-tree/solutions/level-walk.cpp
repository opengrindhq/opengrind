#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findCousins(TreeNode* root, int target) {
        vector<pair<TreeNode*, TreeNode*>> level;
        level.push_back({root, nullptr});
        while (!level.empty()) {
            TreeNode* targetParent = nullptr;
            bool found = false;
            for (auto& entry : level) {
                if (entry.first->val == target) {
                    found = true;
                    targetParent = entry.second;
                    break;
                }
            }
            if (found) {
                vector<int> out;
                for (auto& entry : level) {
                    if (entry.second != targetParent) out.push_back(entry.first->val);
                }
                sort(out.begin(), out.end());
                return out;
            }
            vector<pair<TreeNode*, TreeNode*>> next;
            for (auto& entry : level) {
                if (entry.first->left) next.push_back({entry.first->left, entry.first});
                if (entry.first->right) next.push_back({entry.first->right, entry.first});
            }
            level = next;
        }
        return {};
    }
};
