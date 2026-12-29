#include <vector>
using namespace std;

class Solution {
public:
    int edgeScore(vector<int>& edges) {
        int n = edges.size();
        vector<long long> score(n, 0);
        for (int label = 0; label < n; label++) {
            int target = edges[label];
            score[target] += label;
        }
        int best = 0;
        for (int node = 1; node < n; node++) {
            long long top = score[best];
            if (score[node] > top) best = node;
        }
        return best;
    }
};
