#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPartitionCost(vector<int>& positions, vector<int>& fees, int k) {
        int n = positions.size();
        const long long INF = LLONG_MAX / 4;
        vector<long long> prev(n + 1, INF);  // prev[i]: cheapest split of the first i indexes into the groups so far
        prev[0] = 0;
        long long best = INF;
        int start = 0;  // where the cheapest last group begins
        for (int g = 0; g < min(k, n); g++) {
            vector<long long> cur(n + 1, INF);
            for (int i = 1; i <= n; i++) {
                for (int s = 0; s < i; s++) {
                    if (prev[s] < INF) {
                        long long gap = positions[i - 1] - positions[s];
                        long long cost = prev[s] + gap * gap + fees[s];
                        if (cost < cur[i]) {
                            cur[i] = cost;
                            start = s;
                        }
                    }
                }
            }
            prev = cur;
            best = min(best, prev[n]);
        }
        return (int)best;
    }
};
