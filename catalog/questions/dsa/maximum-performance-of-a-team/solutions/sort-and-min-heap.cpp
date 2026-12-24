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

        priority_queue<int, vector<int>, greater<int>> heap;
        long long speed_sum = 0;
        long long best = 0;

        for (auto& w : workers) {
            int eff = w.first;
            int spd = w.second;

            heap.push(spd);
            speed_sum += spd;
            if (heap.size() > k) {
                // The slowest leaves. k others at least as fast are held, and they stay allowed.
                int dropped = heap.top();
                heap.pop();
                speed_sum -= dropped;
            }

            // Everyone held has an efficiency of at least eff.
            long long performance = speed_sum * eff;
            best = max(best, performance);
        }

        return best % 1000000007;
    }
};
