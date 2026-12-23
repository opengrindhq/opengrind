#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long putMarbles(vector<int>& weights, int k) {
        if (k == 1) return 0;
        int n = weights.size();
        // A cut between two marbles adds both of their weights to the score.
        vector<long long> costs;
        for (int i = 0; i + 1 < n; i++) {
            long long left = weights[i], right = weights[i + 1];
            long long cost = left + right;
            costs.push_back(cost);
        }
        vector<long long> ranked = costs;
        sort(ranked.begin(), ranked.end());
        int cuts = k - 1;
        long long top_sum = 0, bottom_sum = 0;
        for (int j = 0; j < cuts; j++) {
            long long top = ranked[ranked.size() - 1 - j];
            long long bottom = ranked[j];
            top_sum += top;
            bottom_sum += bottom;
        }
        return top_sum - bottom_sum;
    }
};
