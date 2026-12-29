#include <vector>
using namespace std;

class Solution {
public:
    int edgeScore(vector<int>& edges) {
        int n = edges.size();
        int best = 0;
        long long bestScore = -1;
        for (int node = 0; node < n; node++) {
            long long total = 0;
            for (int label = 0; label < n; label++) {
                int target = edges[label];
                if (target == node) total += label;
            }
            if (total > bestScore) {
                best = node;
                bestScore = total;
            }
        }
        return best;
    }
};
