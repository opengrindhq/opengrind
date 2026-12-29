#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
    struct Node {
        int val;
        Node* left = nullptr;
        Node* right = nullptr;
        Node(int v) : val(v) {}
    };

public:
    int maxDepth(vector<int>& arr) {
        // The deque owns the nodes: adding one never moves the others.
        deque<Node> nodes;
        nodes.emplace_back(arr[0]);
        Node* root = &nodes[0];
        int best = 1;
        for (int i = 1; i < (int)arr.size(); i++) {
            int x = arr[i];
            Node* below = root;
            int d = 1;
            while (below) {
                Node* cur = below;
                d++;
                if (x < cur->val) {
                    below = cur->left;
                    if (!below) cur->left = &nodes.emplace_back(x);
                } else {
                    below = cur->right;
                    if (!below) cur->right = &nodes.emplace_back(x);
                }
            }
            best = max(best, d);
        }
        return best;
    }
};
