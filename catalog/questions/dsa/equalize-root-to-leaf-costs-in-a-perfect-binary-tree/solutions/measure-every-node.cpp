#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    // The cost of the dearest path from this node down to a leaf.
    long long dearest(int n, const vector<int>& cost, int node) {
        if (2 * node > n) return cost[node - 1];
        return cost[node - 1] + max(dearest(n, cost, 2 * node), dearest(n, cost, 2 * node + 1));
    }

public:
    int minIncrements(int n, vector<int>& cost) {
        long long total = 0;
        for (int i = 1; i <= n / 2; i++) {
            long long left = dearest(n, cost, 2 * i), right = dearest(n, cost, 2 * i + 1);
            // One raise on the cheaper child lifts every path on its side, so the gap is all there is to pay here.
            long long gap = llabs(left - right);
            total += gap;
        }
        return (int)total;
    }
};
