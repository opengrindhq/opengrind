#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostCover(int n, vector<vector<int>>& orders) {
        vector<vector<pair<long long, int>>> starts(n);
        for (auto& o : orders) starts[o[0]].push_back({o[2], o[1]});
        vector<long long> best(n + 1, 0);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        for (int k = 1; k <= n; k++) {
            int pos = k - 1;
            for (auto& s : starts[pos]) heap.push({best[pos] + s.first, s.second});
            while (heap.top().second < pos) heap.pop();
            best[k] = heap.top().first;
        }
        return (int)best[n];
    }
};
