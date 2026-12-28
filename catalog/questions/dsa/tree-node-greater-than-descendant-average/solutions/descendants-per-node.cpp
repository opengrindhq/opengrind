#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string isStable(vector<int>& values, vector<int>& parent) {
        int n = values.size();
        vector<vector<int>> children(n);
        for (int i = 0; i < n; i++) {
            if (parent[i] != -1) children[parent[i]].push_back(i);
        }

        for (int u = 0; u < n; u++) {
            // Walk everything below u: the list grows as each node adds its children.
            vector<int> below = children[u];
            long long total = 0;
            for (size_t k = 0; k < below.size(); k++) {
                int v = below[k];
                total += values[v];
                for (int c : children[v]) below.push_back(c);
            }
            long long count = below.size();
            long long scaled = values[u] * count; // compared with the total, so nothing is divided
            if (count > 0 && scaled <= total) return "UNSTABLE";
        }
        return "STABLE";
    }
};
