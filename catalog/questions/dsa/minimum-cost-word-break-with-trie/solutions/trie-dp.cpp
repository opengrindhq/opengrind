#include <climits>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostSplit(string& s, vector<string>& words, vector<int>& costs) {
        const long long MOD = 1000000007LL;
        // Nodes are numbered, and node 0 is the root. endCost is -1 at a node where no word ends.
        vector<map<char, int>> nxt(1);
        vector<int> endCost(1, -1);
        for (size_t w = 0; w < words.size(); w++) {
            int tail = 0;
            for (char ch : words[w]) {
                auto it = nxt[tail].find(ch);
                if (it == nxt[tail].end()) {
                    nxt.push_back(map<char, int>());
                    endCost.push_back(-1);
                    nxt[tail][ch] = (int)nxt.size() - 1;
                    tail = (int)nxt.size() - 1;
                } else {
                    tail = it->second;
                }
            }
            endCost[tail] = costs[w];
        }
        int n = (int)s.size();
        const long long INF = LLONG_MAX / 4;
        // best[i] and ways[i]: the lowest cost of splitting s from i on, and how many splits reach it.
        vector<long long> best(n + 1, INF), ways(n + 1, 0);
        best[n] = 0;
        ways[n] = 1;
        for (int i = n - 1; i >= 0; i--) {
            int node = 0;
            for (int j = i; j < n; j++) {
                auto child = nxt[node].find(s[j]);
                if (child == nxt[node].end()) break;
                node = child->second;
                int cost = endCost[node];
                int end = j + 1;
                long long rest = best[end];
                if (cost >= 0 && rest != INF) {
                    long long total = cost + rest;
                    if (total < best[i]) {
                        best[i] = total;
                        ways[i] = ways[end];
                    } else if (total == best[i]) {
                        ways[i] = (ways[i] + ways[end]) % MOD;
                    }
                }
            }
        }
        if (best[0] == INF) return {-1, 0};
        return {(int)best[0], (int)ways[0]};
    }
};
