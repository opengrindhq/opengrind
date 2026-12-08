#include <algorithm>
#include <queue>
#include <vector>

using namespace std;

class Solution {
public:
    int maxPerformance(int n, vector<int>& speed, vector<int>& efficiency, int k) {
        vector<pair<int, int>> workers(n);
        for (int i = 0; i < n; ++i) {
            workers[i] = {efficiency[i], speed[i]};
        }
        sort(workers.rbegin(), workers.rend());

        priority_queue<int, vector<int>, greater<int>> min_heap;
        long long speed_sum = 0;
        long long best = 0;

        for (auto& w : workers) {
            int eff = w.first;
            int spd = w.second;

            min_heap.push(spd);
            speed_sum += spd;
            if (min_heap.size() > k) {
                speed_sum -= min_heap.top();
                min_heap.pop();
            }

            best = max(best, speed_sum * eff);
        }

        return best % 1000000007;
    }
};
