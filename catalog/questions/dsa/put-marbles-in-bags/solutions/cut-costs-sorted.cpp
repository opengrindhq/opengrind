#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long putMarbles(vector<int>& weights, int k) {
        if (k == 1) return 0;
        int n = weights.size();
        vector<long long> costs;
        for (int i = 0; i + 1 < n; i++) {
            costs.push_back((long long)weights[i] + weights[i + 1]);
        }
        sort(costs.begin(), costs.end());
        long long total = 0;
        int cuts = k - 1;
        for (int i = 0; i < cuts; i++) {
            total += costs[costs.size() - 1 - i] - costs[i];
        }
        return total;
    }
};
