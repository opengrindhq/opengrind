#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(string target, vector<string>& words, vector<int>& costs) {
        const long long INF = 1LL << 60;
        vector<array<int, 26>> nxt(1);
        nxt[0].fill(-1);
        vector<long long> cost(1, INF);
        vector<int> depth(1, 0);
        for (size_t w = 0; w < words.size(); w++) {
            int node = 0;
            for (char ch : words[w]) {
                int k = ch - 'a';
                if (nxt[node][k] < 0) {
                    nxt[node][k] = nxt.size();
                    array<int, 26> blank;
                    blank.fill(-1);
                    nxt.push_back(blank);
                    cost.push_back(INF);
                    depth.push_back(depth[node] + 1);
                }
                node = nxt[node][k];
            }
            if (costs[w] < cost[node]) cost[node] = costs[w];
        }

        int size = nxt.size();
        vector<int> fail(size, 0), out(size, 0), queue;
        for (int k = 0; k < 26; k++) {
            if (nxt[0][k] < 0) nxt[0][k] = 0;
            else queue.push_back(nxt[0][k]);
        }
        for (size_t head = 0; head < queue.size(); head++) {
            int node = queue[head];
            out[node] = cost[node] < INF ? node : out[fail[node]];
            for (int k = 0; k < 26; k++) {
                int v = nxt[node][k];
                if (v < 0) {
                    nxt[node][k] = nxt[fail[node]][k];
                } else {
                    fail[v] = nxt[fail[node]][k];
                    queue.push_back(v);
                }
            }
        }

        int n = target.size();
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        int state = 0;
        for (int i = 0; i < n; i++) {
            state = nxt[state][target[i] - 'a'];
            // Every word ending here is on this chain, and no two have the same length.
            for (int node = out[state]; node != 0; node = out[fail[node]]) {
                long long cand = best[i + 1 - depth[node]] + cost[node];
                if (cand < best[i + 1]) best[i + 1] = cand;
            }
        }
        return best[n] >= INF ? -1 : (int)best[n];
    }
};
