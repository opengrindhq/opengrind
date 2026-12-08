#include <string>
#include <vector>
using namespace std;

class Codec {
public:
    string serialize(Node* root) {
        string out;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            if (!out.empty()) out += ',';
            out += to_string(node->val) + ":" + to_string(node->children.size());
            for (int i = (int)node->children.size() - 1; i >= 0; i--) stack.push_back(node->children[i]);
        }
        return out;
    }

    Node* deserialize(string data) {
        Node* root = nullptr;
        vector<Node*> open;
        vector<int> left;
        size_t pos = 0;
        while (pos < data.size()) {
            size_t end = data.find(',', pos);
            if (end == string::npos) end = data.size();
            string token = data.substr(pos, end - pos);
            pos = end + 1;
            size_t colon = token.find(':');
            int val = stoi(token.substr(0, colon));
            int count = stoi(token.substr(colon + 1));
            Node* node = new Node(val, {});
            if (open.empty()) {
                root = node;
            } else {
                open.back()->children.push_back(node);
                if (--left.back() == 0) {
                    open.pop_back();
                    left.pop_back();
                }
            }
            if (count > 0) {
                open.push_back(node);
                left.push_back(count);
            }
        }
        return root;
    }
};
