#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* encodeNary(vector<int>& tokens) {
        int rootLabel = tokens[0];
        TreeNode* root = new TreeNode(rootLabel);
        unordered_map<int, TreeNode*> nodes;
        nodes[rootLabel] = root;
        vector<int> order{rootLabel};
        size_t pos = 1;
        for (size_t qi = 0; qi < order.size(); qi++) {
            int parent = order[qi];
            TreeNode* node = nodes[parent];
            vector<int> children;
            while (tokens[pos] != -1) children.push_back(tokens[pos++]);
            pos++;
            if (children.empty()) continue;
            for (int c : children) nodes[c] = new TreeNode(c);
            node->left = nodes[children[0]];
            for (size_t i = 0; i + 1 < children.size(); i++) nodes[children[i]]->right = nodes[children[i + 1]];
            order.insert(order.end(), children.begin(), children.end());
        }
        return root;
    }
};
