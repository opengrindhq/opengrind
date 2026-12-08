#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    long long maximumImportance(int n, vector<vector<int>>& roads) {
        vector<long long> degree(n, 0);
        for (auto& r : roads) {
            degree[r[0]]++;
            degree[r[1]]++;
        }
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return degree[a] < degree[b]; });
        long long total = 0;
        for (int i = 0; i < n; i++) total += (long long)(i + 1) * degree[order[i]];
        return total;
    }
};
