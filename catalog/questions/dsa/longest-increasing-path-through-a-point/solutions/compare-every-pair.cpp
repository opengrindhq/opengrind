#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPathLength(vector<vector<int>>& coordinates, int k) {
        int n = coordinates.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int p, int q) { return coordinates[p][0] < coordinates[q][0]; });
        // before[end]: the most points in a path that ends at point end.
        vector<int> before(n, 0);
        for (int a = 0; a < n; a++) {
            int end = order[a];
            int lead = 0;  // the longest path ending lower left of it
            for (int b = 0; b < a; b++) {
                int q = order[b];
                if (coordinates[q][0] < coordinates[end][0] && coordinates[q][1] < coordinates[end][1]) {
                    lead = max(lead, before[q]);
                }
            }
            before[end] = lead + 1;
        }
        // after[start]: the most points in a path that starts at point start.
        vector<int> after(n, 0);
        for (int a = n - 1; a >= 0; a--) {
            int start = order[a];
            int tail = 0;  // the longest path starting upper right of it
            for (int b = a + 1; b < n; b++) {
                int q = order[b];
                if (coordinates[q][0] > coordinates[start][0] && coordinates[q][1] > coordinates[start][1]) {
                    tail = max(tail, after[q]);
                }
            }
            after[start] = tail + 1;
        }
        return before[k] + after[k] - 1;
    }
};
