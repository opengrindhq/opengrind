#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int largestPathValue(string colors, vector<vector<int>>& edges) {
        int n = colors.size();
        vector<vector<int>> out(n);
        vector<int> waiting(n, 0);
        for (auto& e : edges) {
            out[e[0]].push_back(e[1]);
            waiting[e[1]]++;
        }
        // tally[v][c]: the most nodes of color c on any path that ends at v.
        vector<vector<int>> tally(n, vector<int>(26, 0));
        vector<int> order;
        for (int v = 0; v < n; v++) {
            if (waiting[v] == 0) order.push_back(v);
        }
        int best = 0;
        for (size_t head = 0; head < order.size(); head++) {
            int v = order[head];
            int c = colors[v] - 'a';
            tally[v][c]++;
            best = max(best, tally[v][c]);
            for (int w : out[v]) {
                for (int k = 0; k < 26; k++) {
                    tally[w][k] = max(tally[w][k], tally[v][k]);
                }
                if (--waiting[w] == 0) order.push_back(w);
            }
        }
        return (int)order.size() == n ? best : -1;
    }
};
