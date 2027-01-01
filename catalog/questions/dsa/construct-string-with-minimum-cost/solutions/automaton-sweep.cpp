#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(string target, vector<string>& words, vector<int>& costs) {
        const long long INF = 1LL << 60;
        // Prefix tree of the words. cost[node] is the cheapest word ending exactly there, depth[node] its length.
        vector<unordered_map<char, int>> children(1);
        vector<int> parent(1, -1);
        string letter(1, ' ');
        vector<long long> cost(1, INF);
        vector<int> depth(1, 0);
        for (size_t w = 0; w < words.size(); w++) {
            int node = 0;
            for (char ch : words[w]) {
                if (!children[node].count(ch)) {
                    children[node][ch] = (int)children.size();
                    children.emplace_back();
                    parent.push_back(node);
                    letter.push_back(ch);
                    cost.push_back(INF);
                    depth.push_back(depth[node] + 1);
                }
                node = children[node][ch];
            }
            cost[node] = min(cost[node], (long long)costs[w]);
        }

        // Failure links: fail[node] is the longest proper suffix of the node's text that is also a node. out[node] is
        // the nearest node on its chain of links (itself included) that ends a word, or 0 if none.
        vector<int> fail(children.size(), 0), out(children.size(), 0), queue;
        for (auto& branch : children[0]) queue.push_back(branch.second);
        for (size_t head = 0; head < queue.size(); head++) {
            int node = queue[head];
            if (parent[node] != 0) {
                int link = fail[parent[node]];
                while (link != 0 && !children[link].count(letter[node])) link = fail[link];
                auto next = children[link].find(letter[node]);
                fail[node] = next == children[link].end() ? 0 : next->second;
            }
            out[node] = cost[node] < INF ? node : out[fail[node]];
            for (auto& branch : children[node]) queue.push_back(branch.second);
        }

        int n = target.size();
        vector<long long> best(n + 1, INF);  // best[i] is the cheapest cost of building the first i letters
        best[0] = 0;
        int state = 0;
        for (int end = 1; end <= n; end++) {
            char ch = target[end - 1];
            while (state != 0 && !children[state].count(ch)) state = fail[state];
            auto next = children[state].find(ch);
            state = next == children[state].end() ? 0 : next->second;
            // Every word ending here is on this chain, and no two have the same length.
            for (int match = out[state]; match != 0; match = out[fail[match]]) {
                int start = end - depth[match];
                long long total = best[start] + cost[match];
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] >= INF ? -1 : (int)best[n];
    }
};
