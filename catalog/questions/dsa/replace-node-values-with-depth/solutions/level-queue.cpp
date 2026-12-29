#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> replaceWithDepth(vector<int>& nodes) {
        vector<int> out = nodes;
        // Queue items are (slot of a real node, its depth). Real nodes are queued in list order.
        queue<pair<int, int>> waiting;
        waiting.push({0, 0});
        int nextSlot = 1;
        while (!waiting.empty()) {
            auto [pos, depth] = waiting.front();
            waiting.pop();
            out[pos] = depth;
            // The next two unused slots belong to this node.
            int left = nextSlot, right = nextSlot + 1;
            nextSlot += 2;
            int childDepth = depth + 1;
            for (int slot : {left, right}) {
                if (slot < (int)nodes.size() && nodes[slot] != -1) {
                    waiting.push({slot, childDepth});
                }
            }
        }
        return out;
    }
};
