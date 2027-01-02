#include <cstdlib>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> sizeGapAfterEdges(int n, vector<vector<int>>& edges) {
        vector<int> parent(n), sizes(n, 1);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto rootOf = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        int even = 0, odd = 0, gap = 0;
        vector<int> result;
        for (auto& e : edges) {
            int a = rootOf(e[0]), b = rootOf(e[1]);
            if (a != b) {
                for (int r : {a, b}) {
                    if (sizes[r] >= 2) {
                        if (sizes[r] % 2 == 0) even--; else odd--;
                    }
                }
                if (sizes[a] < sizes[b]) swap(a, b);
                int kept = sizes[a], moved = sizes[b];
                int merged = kept + moved;
                parent[b] = a;
                sizes[a] = merged;
                if (merged % 2 == 0) even++; else odd++;
            }
            gap = abs(even - odd);
            result.push_back(gap);
        }
        return result;
    }
};
