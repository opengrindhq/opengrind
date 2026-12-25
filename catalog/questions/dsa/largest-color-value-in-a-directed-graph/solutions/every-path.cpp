#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    string colors;
    vector<vector<int>> out;
    vector<bool> onPath;
    vector<int> counts;
    int best = 0;
    bool loop = false;

    void walk(int v) {
        if (onPath[v]) {
            loop = true;
            return;
        }
        onPath[v] = true;
        int c = colors[v] - 'a';
        // same: how many nodes on this walk share v's color, v included.
        int same = counts[c] + 1;
        counts[c] = same;
        best = max(best, same);
        for (int w : out[v]) {
            walk(w);
            if (loop) break;
        }
        counts[c]--;
        onPath[v] = false;
    }

public:
    int largestPathValue(string colors, vector<vector<int>>& edges) {
        int n = colors.size();
        this->colors = colors;
        out.assign(n, {});
        for (auto& e : edges) out[e[0]].push_back(e[1]);
        onPath.assign(n, false);
        counts.assign(26, 0);
        best = 0;
        loop = false;
        for (int s = 0; s < n; s++) {
            walk(s);
            if (loop) return -1;
        }
        return best;
    }
};
