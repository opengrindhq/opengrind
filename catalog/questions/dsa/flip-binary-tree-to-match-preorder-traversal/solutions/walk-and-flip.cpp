#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> flipMatchVoyage(TreeNode* root, vector<int>& voyage) {
        vector<int> flips;
        int position = 0;
        if (!walk(root, voyage, position, flips)) return {-1};
        return flips;
    }

private:
    bool walk(TreeNode* node, vector<int>& voyage, int& position, vector<int>& flips) {
        if (node == nullptr) return true;
        // The walk must reach this node at the next place in the voyage.
        if (node->val != voyage[position]) return false;
        position++;
        // Only a present left child that is not next forces a flip.
        if (node->left != nullptr && node->left->val != voyage[position]) {
            flips.push_back(node->val);
            swap(node->left, node->right);
        }
        return walk(node->left, voyage, position, flips) && walk(node->right, voyage, position, flips);
    }
};
