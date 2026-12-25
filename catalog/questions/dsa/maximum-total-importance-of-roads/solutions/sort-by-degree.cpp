#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    long long maximumImportance(int n, vector<vector<int>>& roads) {
        vector<int> degree(n, 0);
        for (auto& road : roads) {
            int a = road[0], b = road[1];
            degree[a]++;
            degree[b]++;
        }
        // Cities in increasing order of roads; the city with the most roads takes the largest value.
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return degree[x] < degree[y]; });
        long long total = 0;
        for (int value = 1; value <= n; value++) {
            int city = order[value - 1];
            long long added = (long long)value * degree[city];
            total += added;
        }
        return total;
    }
};
