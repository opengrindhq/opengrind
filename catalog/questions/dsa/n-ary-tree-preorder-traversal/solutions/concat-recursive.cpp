class Solution {
public:
    vector<int> preorder(Node* root) {
        if (!root) return {};
        vector<int> result = {root->val};
        for (Node* child : root->children) {
            vector<int> part = preorder(child);
            // A join builds a new list, so everything in result is copied again.
            vector<int> joined = result;
            joined.insert(joined.end(), part.begin(), part.end());
            result = joined;
        }
        return result;
    }
};
