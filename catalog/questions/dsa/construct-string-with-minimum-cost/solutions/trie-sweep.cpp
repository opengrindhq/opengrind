#include <deque>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    static constexpr long long INF = 1LL << 60;

    struct Node {
        unordered_map<char, Node*> children;
        long long cost = INF;  // the cheapest word ending here, or INF if none does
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
                    node->children[letter] = &nodes.back();
                }
                node = node->children[letter];
            }
            node->cost = min(node->cost, (long long)costs[w]);
        }

        int n = target.size();
        vector<long long> best(n + 1, INF);  // best[i] is the cheapest cost of building the first i letters
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == INF) continue;
            Node* node = root;
            for (int end = start + 1; end <= n; end++) {
                auto next = node->children.find(target[end - 1]);
                if (next == node->children.end()) break;
                node = next->second;
                long long total = best[start] + node->cost;
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] == INF ? -1 : (int)best[n];
    }
};
