#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCycleWeight(vector<int>& target, vector<int>& weight) {
        int n = target.size();
        long long best = LLONG_MIN;
        for (int start = 0; start < n; start++) {
            long long total = 0;
            int node = start;
            // A cycle has at most n edges, so n steps are enough to come back.
            for (int steps = 1; steps <= n; steps++) {
                total += weight[node];
                node = target[node];
                if (node == start) {
                    best = max(best, total);
                    break;
                }
            }
        }
        return (int)best;
    }
};
