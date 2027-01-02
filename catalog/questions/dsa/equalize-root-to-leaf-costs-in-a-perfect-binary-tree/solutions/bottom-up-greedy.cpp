#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minIncrements(int n, vector<int>& cost) {
        // Node i is cost[i - 1]; a 1-indexed copy keeps the children of node i at 2 * i and 2 * i + 1.
        vector<long long> c(n + 1, 0);
        for (int i = 0; i < n; i++) c[i + 1] = cost[i];
        long long total = 0;
        for (int i = n / 2; i >= 1; i--) {
            long long left = c[2 * i], right = c[2 * i + 1];
            long long gap = llabs(left - right);
            total += gap;
            c[i] += max(left, right);
        }
        return (int)total;
    }
};
