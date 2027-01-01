#include <deque>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long INF = 1LL << 60;

    struct Node {
        unordered_map<char, Node*> children;
        int depth = 0;          // how many letters are on the path to this node
        long long cost = INF;   // the cheapest word ending here, or INF if none does
        Node* fail = nullptr;   // the node for the longest proper suffix of this node's letters
        Node* out = nullptr;    // the first node where a word ends: this one, or the nearest along the links
    };

public:
    int minimumCost(string target, vector<string>& words, vector<int>& costs) {
        deque<Node> nodes(1);  // owns every node; a deque never moves the ones it holds
        Node* root = &nodes[0];
        for (size_t w = 0; w < words.size(); w++) {
            Node* node = root;
            for (char letter : words[w]) {
                if (!node->children.count(letter)) {
                    nodes.emplace_back();
                    nodes.back().depth = node->depth + 1;
                    node->children[letter] = &nodes.back();
                }
                node = node->children[letter];
            }
            node->cost = min(node->cost, (long long)costs[w]);
        }

        // Breadth first, so a node's link is ready before its children need it.
        vector<Node*> queue = {root};
        for (size_t head = 0; head < queue.size(); head++) {
            Node* node = queue[head];
            for (auto& [letter, child] : node->children) {
                Node* link = node->fail;
                while (link && !link->children.count(letter)) link = link->fail;
                child->fail = link ? link->children[letter] : root;
                child->out = child->cost < INF ? child : child->fail->out;
                queue.push_back(child);
            }
        }

        int n = target.size();
        vector<long long> best(n + 1, INF);  // best[i] is the cheapest cost of building the first i letters
        best[0] = 0;
        Node* state = root;
        for (int end = 1; end <= n; end++) {
            char ch = target[end - 1];
            while (state != root && !state->children.count(ch)) state = state->fail;
            auto next = state->children.find(ch);
            state = next == state->children.end() ? root : next->second;
            // Every word ending here is on this chain, and no two have the same length.
            for (Node* match = state->out; match; match = match->fail->out) {
                int start = end - match->depth;
                long long total = best[start] + match->cost;
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] >= INF ? -1 : (int)best[n];
    }
};
