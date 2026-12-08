class Codec {
public:
    string serialize(TreeNode* root) {
        string out;
        write(root, out);
        return out;
    }

    TreeNode* deserialize(string data) {
        stringstream in(data);
        return read(in);
    }

private:
    void write(TreeNode* n, string& out) {
        if (!out.empty()) out += ',';
        if (!n) {
            out += '#';
            return;
        }
        out += to_string(n->val);
        write(n->left, out);
        write(n->right, out);
    }

    TreeNode* read(stringstream& in) {
        string v;
        getline(in, v, ',');
        if (v == "#") return nullptr;
        TreeNode* n = new TreeNode(stoi(v));
        n->left = read(in);
        n->right = read(in);
        return n;
    }
};
