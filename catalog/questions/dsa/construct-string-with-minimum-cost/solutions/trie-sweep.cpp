#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(string target, vector<string>& words, vector<int>& costs) {
        const long long INF = 1LL << 60;
        // Prefix tree of the words. Node 0 is the root; cost[node] is the cheapest word ending there, or INF.
        vector<unordered_map<char, int>> children(1);
        vector<long long> cost(1, INF);
        for (size_t w = 0; w < words.size(); w++) {
            int node = 0;
            for (char ch : words[w]) {
                if (!children[node].count(ch)) {
                    children[node][ch] = (int)children.size();
                    children.emplace_back();
                    cost.push_back(INF);
                }
                node = children[node][ch];
            }
            cost[node] = min(cost[node], (long long)costs[w]);
        }

        int n = target.size();
        vector<long long> best(n + 1, INF);  // best[i] is the cheapest cost of building the first i letters
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            if (best[start] == INF) continue;
            int node = 0;
            for (int end = start + 1; end <= n; end++) {
                auto next = children[node].find(target[end - 1]);
                if (next == children[node].end()) break;
                node = next->second;
                long long total = best[start] + cost[node];
                if (total < best[end]) best[end] = total;
            }
        }
        return best[n] == INF ? -1 : (int)best[n];
    }
};
