class Solution {
public:
    Node* connect(Node* root) {
        vector<Node*> depth;
        if (root) depth.push_back(root);
        while (!depth.empty()) {
            for (size_t i = 0; i + 1 < depth.size(); i++) {
                Node* a = depth[i];
                Node* b = depth[i + 1];
                a->next = b;
            }
            vector<Node*> below;
            for (Node* node : depth) {
                for (Node* child : {node->left, node->right}) {
                    if (child) below.push_back(child);
                }
            }
            depth = below;
        }
        return root;
    }
};
