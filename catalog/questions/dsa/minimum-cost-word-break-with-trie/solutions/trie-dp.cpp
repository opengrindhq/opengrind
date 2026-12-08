#include <climits>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostSplit(string& s, vector<string>& words, vector<int>& costs) {
        const long long MOD = 1000000007LL;
        vector<map<char, int>> nxt(1);
        vector<int> endCost(1, -1);
        for (size_t w = 0; w < words.size(); w++) {
            int node = 0;
            for (char ch : words[w]) {
                auto it = nxt[node].find(ch);
                if (it == nxt[node].end()) {
                    nxt.push_back(map<char, int>());
                    endCost.push_back(-1);
                    nxt[node][ch] = (int)nxt.size() - 1;
                    node = (int)nxt.size() - 1;
                } else {
                    node = it->second;
                }
            }
            endCost[node] = costs[w];
        }
        int n = (int)s.size();
        const long long INF = LLONG_MAX / 4;
        vector<long long> best(n + 1, INF), ways(n + 1, 0);
        best[n] = 0;
        ways[n] = 1;
        for (int i = n - 1; i >= 0; i--) {
            int node = 0;
            for (int j = i; j < n; j++) {
                auto it = nxt[node].find(s[j]);
                if (it == nxt[node].end()) break;
                node = it->second;
                if (endCost[node] >= 0 && best[j + 1] != INF) {
                    long long cand = endCost[node] + best[j + 1];
                    if (cand < best[i]) {
                        best[i] = cand;
                        ways[i] = ways[j + 1];
                    } else if (cand == best[i]) {
                        ways[i] = (ways[i] + ways[j + 1]) % MOD;
                    }
                }
            }
        }
        if (best[0] == INF) return {-1, 0};
        return {(int)best[0], (int)ways[0]};
    }
};
