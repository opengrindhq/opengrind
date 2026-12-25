#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCycle(vector<int>& edges) {
        int n = edges.size();
        int best = -1;
        for (int start = 0; start < n; start++) {
            unordered_map<int, int> stepOf;  // the step at which this walk reached each node
            int node = start, step = 0;
            while (node != -1 && !stepOf.count(node)) {
                stepOf[node] = step;
                step++;
                node = edges[node];
            }
            if (node != -1) {
                int first = stepOf[node]; // when this walk first reached the node
                int loop = step - first;
                best = max(best, loop);
            }
        }
        return best;
    }
};
