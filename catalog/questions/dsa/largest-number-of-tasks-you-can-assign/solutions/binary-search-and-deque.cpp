#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTaskAssign(vector<int>& tasks, vector<int>& workers, int pills, int strength) {
        sort(tasks.begin(), tasks.end());
        sort(workers.begin(), workers.end());
        int n = tasks.size(), m = workers.size();

        auto canFinish = [&](int k) {
            deque<long long> window;  // tasks some worker can reach with a pill, easiest at the front
            int nextTask = 0;
            int left = pills;
            for (int i = m - k; i < m; i++) {
                long long w = workers[i];
                while (nextTask < k && tasks[nextTask] <= w + strength) {
                    window.push_back(tasks[nextTask++]);
                }
                if (!window.empty() && window.front() <= w) {
                    window.pop_front();
                } else if (!window.empty() && left > 0) {
                    window.pop_back();
                    left--;
                } else {
                    return false;
                }
            }
            return true;
        };

        int lo = 0, hi = min(n, m);
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (canFinish(mid)) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }
};
