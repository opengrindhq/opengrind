#include <vector>
using namespace std;

class Solution {
public:
    bool canColor(int n, vector<vector<int>>& edges, int m) {
        vector<int> color(n, 0);  // color[v] is the color of vertex v
        while (true) {
            bool clash = false;
            for (auto& e : edges) {
                if (color[e[0]] == color[e[1]]) {
                    clash = true;
                    break;
                }
            }
            if (!clash) return true;
            // The next coloring: count up, with the last vertex changing fastest.
            int v = n - 1;
            while (v >= 0 && color[v] == m - 1) color[v--] = 0;
            if (v < 0) return false;
            color[v]++;
        }
    }
};
