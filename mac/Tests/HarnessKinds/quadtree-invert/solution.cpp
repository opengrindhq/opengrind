class Solution {
public:
    Node* invert(Node* root) {
        if (!root) return nullptr;
        if (root->isLeaf) {
            root->val = !root->val;
        } else {
            for (Node* c : {root->topLeft, root->topRight, root->bottomLeft, root->bottomRight}) invert(c);
        }
        return root;
    }
};
