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
            // Last child first, so the first child ends up on top.
            for (int i = (int)node->children.size() - 1; i >= 0; i--) stack.push_back(node->children[i]);
        }
        return out;
    }

    Node* deserialize(string data) {
        Node* rebuilt = nullptr;
        vector<Node*> openNodes;
        vector<int> left;  // left[i]: children of openNodes[i] still to read
        size_t pos = 0;
        while (pos < data.size()) {
            size_t end = data.find(',', pos);
            if (end == string::npos) end = data.size();
            string token = data.substr(pos, end - pos);
            pos = end + 1;
            size_t colon = token.find(':');
            int value = stoi(token.substr(0, colon));
            int count = stoi(token.substr(colon + 1));
            Node* node = new Node(value, {});
            if (openNodes.empty()) {
                rebuilt = node;
            } else {
                openNodes.back()->children.push_back(node);
                if (--left.back() == 0) {
                    openNodes.pop_back();
                    left.pop_back();
                }
            }
            if (count > 0) {
                openNodes.push_back(node);
                left.push_back(count);
            }
        }
        return rebuilt;
    }
};
