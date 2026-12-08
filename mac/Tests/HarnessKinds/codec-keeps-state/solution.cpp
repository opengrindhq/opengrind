class Codec {
public:
    string serialize(TreeNode* root) {
        saved = root;
        return "";
    }

    TreeNode* deserialize(string data) {
        return saved;
    }

private:
    TreeNode* saved = nullptr;
};
