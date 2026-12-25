#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int diameter(Node* root) {
        vector<Node*> nodes;
        unordered_map<Node*, vector<Node*>> adjacent;
        vector<Node*> stack{root};
        while (!stack.empty()) {
            Node* node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            for (Node* child : node->children) {
                adjacent[child].push_back(node);
                adjacent[node].push_back(child);
                stack.push_back(child);
            }
        }
        int best = 0;
        for (Node* start : nodes) {
            unordered_map<Node*, int> dist{{start, 0}};
            queue<Node*> queue;
            queue.push(start);
            // far: the edges from start to the node farthest from it.
            int far = 0;
            while (!queue.empty()) {
                Node* current = queue.front();
                queue.pop();
                far = max(far, dist[current]);
                for (Node* nxt : adjacent[current]) {
                    if (!dist.count(nxt)) {
                        dist[nxt] = dist[current] + 1;
                        queue.push(nxt);
                    }
                }
            }
            best = max(best, far);
        }
        return best;
    }
};
