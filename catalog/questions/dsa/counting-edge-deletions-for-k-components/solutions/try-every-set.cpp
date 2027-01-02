#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countEdgeDeletions(int n, int k, int m) {
        vector<pair<int, int>> edges;
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) edges.push_back({a, b});
        }
        // Each mask is one set of deleted edges: bit i says whether edge i goes.
        // More than 62 edges would never finish, so the mask needn't hold them.
        long long sets = 1LL << min((int)edges.size(), 62);
        long long count = 0;
        for (long long mask = 0; mask < sets; mask++) {
            vector<pair<int, int>> kept;
            for (int i = 0; i < (int)edges.size(); i++) {
                if (i > 62 || !(mask >> i & 1)) kept.push_back(edges[i]);
            }
            int deleted = (int)(edges.size() - kept.size());
            vector<int> label(n + 1);
            for (int v = 0; v <= n; v++) label[v] = v;
            int pieces = n;
            for (auto [a, b] : kept) {
                if (label[a] != label[b]) {
                    int old = label[b], fresh = label[a];
                    for (int& x : label) {
                        if (x == old) x = fresh;
                    }
                    pieces--;
                }
            }
            if (pieces == k && deleted > 0) count++;
        }
        return (int)(count % m);
    }
};
