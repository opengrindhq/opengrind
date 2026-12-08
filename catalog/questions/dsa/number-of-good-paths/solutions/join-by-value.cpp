#include <algorithm>
#include <map>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfGoodPaths(vector<int>& vals, vector<vector<int>>& edges) {
        int n = vals.size();
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        // For each group, how many of its nodes hold each value.
        vector<map<int, int>> counts(n);
        for (int i = 0; i < n; i++) counts[i][vals[i]] = 1;

        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        // Join edges in order of the larger value at their ends, so each join is made at the value that limits it.
        vector<vector<int>> order = edges;
        sort(order.begin(), order.end(), [&](const vector<int>& x, const vector<int>& y) {
            return max(vals[x[0]], vals[x[1]]) < max(vals[y[0]], vals[y[1]]);
        });
        long long answer = n;
        for (const vector<int>& e : order) {
            int w = max(vals[e[0]], vals[e[1]]);
            int ra = find(e[0]), rb = find(e[1]);
            auto ia = counts[ra].find(w), ib = counts[rb].find(w);
            if (ia != counts[ra].end() && ib != counts[rb].end()) {
                answer += (long long)ia->second * ib->second;
            }
            if (counts[ra].size() < counts[rb].size()) swap(ra, rb);
            parent[rb] = ra;
            for (const auto& kv : counts[rb]) counts[ra][kv.first] += kv.second;
            counts[rb].clear();
        }
        return (int)answer;
    }
};
