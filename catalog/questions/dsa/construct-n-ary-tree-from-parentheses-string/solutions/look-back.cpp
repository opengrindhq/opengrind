#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    Node* buildTree(string s) {
        unordered_map<int, Node*> nodeAt;  // Each node, by the position of its opening bracket.
        Node* root = nullptr;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] != '(') continue;
            Node* node = new Node((int)nodeAt.size() + 1, vector<Node*>());
            nodeAt[i] = node;
            // Look back, past every pair that has closed, for the nearest bracket still open.
            int closed = 0;
            int j = i - 1;
            while (j >= 0) {
                if (s[j] == ')') closed++;
                else if (closed > 0) closed--;
                else break;
                j--;
            }
            if (j < 0) {
                root = node;
            } else {
                Node* parent = nodeAt[j];
                parent->children.push_back(node);
            }
        }
        return root;
    }
};
