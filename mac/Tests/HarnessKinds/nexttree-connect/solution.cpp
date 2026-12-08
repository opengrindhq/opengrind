class Solution {
public:
    Node* connect(Node* root) {
        vector<Node*> level;
        if (root) level.push_back(root);
        while (!level.empty()) {
            for (size_t i = 0; i + 1 < level.size(); i++) level[i]->next = level[i + 1];
            vector<Node*> below;
            for (Node* n : level) {
                if (n->left) below.push_back(n->left);
                if (n->right) below.push_back(n->right);
            }
            level = below;
        }
        return root;
    }
};
