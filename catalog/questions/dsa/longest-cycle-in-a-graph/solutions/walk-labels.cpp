#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCycle(vector<int>& edges) {
        int n = edges.size();
        vector<int> walkOf(n, -1);
        vector<int> stepOf(n, 0);
        int best = -1;
        for (int start = 0; start < n; start++) {
            if (walkOf[start] != -1) continue;
            int node = start, step = 0;
            while (node != -1 && walkOf[node] == -1) {
                walkOf[node] = start;
                stepOf[node] = step;
                step++;
                node = edges[node];
            }
            if (node != -1 && walkOf[node] == start) {
                int first = stepOf[node]; // when this walk first reached the node
                int loop = step - first;
                best = max(best, loop);
            }
        }
        return best;
    }
};
