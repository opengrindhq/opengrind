#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double exchangeRate(int n, vector<vector<int>>& pairs, vector<double>& rates, int source, int target) {
        vector<vector<pair<int, double>>> graph(n);
        for (size_t i = 0; i < pairs.size(); i++) {
            int a = pairs[i][0], b = pairs[i][1];
            double back = 1.0 / rates[i];
            graph[a].push_back({b, rates[i]});
            graph[b].push_back({a, back});
        }
        vector<double> amount(n, -1.0);
        amount[source] = 1.0;
        queue<int> q;
        q.push(source);
        while (!q.empty()) {
            int cur = q.front();
            q.pop();
            if (cur == target) return amount[cur];
            for (auto [nxt, buys] : graph[cur]) {
                double bought = amount[cur] * buys;
                if (amount[nxt] < 0) {
                    amount[nxt] = bought;
                    q.push(nxt);
                }
            }
        }
        return -1.0;
    }
};
