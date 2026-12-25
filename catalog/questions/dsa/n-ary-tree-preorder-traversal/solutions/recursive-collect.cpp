class Solution {
public:
    vector<int> preorder(Node* root) {
        vector<int> out;
        walk(root, out);
        return out;
    }

private:
    void walk(Node* node, vector<int>& out) {
        if (!node) return;
        out.push_back(node->val);
        for (Node* child : node->children) walk(child, out);
    }
};
