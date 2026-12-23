#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    int minMultiplications(vector<int>& dims) {
        int least = cost(dims, 0, (int)dims.size() - 2);
        return least;
    }

private:
    // Cheapest way to multiply matrices i through j, counted from 0.
    int cost(const vector<int>& dims, int i, int j) {
        if (i == j) return 0;
        int cheapest = INT_MAX;
        for (int k = i; k < j; k++) {
            // The last join comes after matrix k. The two sides share the size dims[k + 1].
            int before = cost(dims, i, k);
            int after = cost(dims, k + 1, j);
            int rows = dims[i];
            int shared = dims[k + 1];
            int cols = dims[j + 1];
            int join = rows * shared * cols;
            int total = before + after + join;
            cheapest = min(cheapest, total);
        }
        return cheapest;
    }
};
