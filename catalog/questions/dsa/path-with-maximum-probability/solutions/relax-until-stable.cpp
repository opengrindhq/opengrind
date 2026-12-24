#include <vector>
using namespace std;

class Solution {
public:
    double maxProbability(int n, vector<vector<int>>& edges, vector<double>& succProb, int startNode, int endNode) {
        vector<double> best(n, 0.0);
        best[startNode] = 1.0;
        bool changed = true;
        while (changed) {
            changed = false;
            for (size_t i = 0; i < edges.size(); i++) {
                int a = edges[i][0], b = edges[i][1];
                double p = succProb[i];
                if (best[a] * p > best[b]) {
                    best[b] = best[a] * p;
                    changed = true;
                }
                if (best[b] * p > best[a]) {
                    best[a] = best[b] * p;
                    changed = true;
                }
            }
        }
        return best[endNode];
    }
};
