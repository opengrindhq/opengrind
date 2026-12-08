#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepaintCost(vector<int>& colors, vector<int>& costs, vector<vector<int>>& pairs) {
        int n = colors.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (auto& p : pairs) {
            int ra = root(p[0]), rb = root(p[1]);
            if (ra != rb) parent[ra] = rb;
        }
        vector<map<int, long long>> paint(n);
        for (int i = 0; i < n; i++) paint[root(i)][colors[i]] += costs[i];
        long long total = 0;
        for (auto& m : paint) {
            long long sum = 0, best = 0;
            for (auto& kv : m) {
                sum += kv.second;
                best = max(best, kv.second);
            }
            total += sum - best;
        }
        return (int)total;
    }
};
