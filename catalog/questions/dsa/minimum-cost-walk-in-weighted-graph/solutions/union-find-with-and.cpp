#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minimumCost(int n, vector<vector<int>>& edges, vector<vector<int>>& query) {
        // Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
        const int allBits = (1 << 17) - 1;
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        // cost[root] is the AND of every link weight inside that root's piece of stations.
        vector<int> cost(n, allBits);
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto &e : edges) {
            int w = e[2];
            int ru = root(e[0]), rv = root(e[1]);
            int merged;
            if (ru != rv) {
                parent[ru] = rv;
                merged = cost[ru] & cost[rv] & w;
            } else {
                merged = cost[rv] & w;
            }
            cost[rv] = merged;
        }
        vector<int> answers;
        for (auto &q : query) {
            int rs = root(q[0]), rt = root(q[1]);
            answers.push_back(rs == rt ? cost[rs] : -1);
        }
        return answers;
    }
};
