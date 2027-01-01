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

        // The k easiest tasks against the k strongest workers, walked from the weakest of them up.
        auto canFinish = [&](int k) {
            deque<int> window;  // positions of untaken tasks within reach of a pill, easiest at the front
            int nextTask = 0;
            int left = pills;
            for (int i = m - k; i < m; i++) {
                long long w = workers[i];
                long long reach = w + strength;
                while (nextTask < k && tasks[nextTask] <= reach) {
                    window.push_back(nextTask);
                    nextTask++;
                }
                bool alone = !window.empty() && tasks[window.front()] <= w;
                int task;
                if (alone) {
                    task = window.front();  // the easiest task, with no pill
                    window.pop_front();
                } else if (!window.empty() && left > 0) {
                    left--;
                    task = window.back();  // the hardest task a pill can reach
                    window.pop_back();
                } else {
                    task = -1;
                }
                if (task < 0) return false;  // this worker has nothing to do, so k is too many
            }
            return true;
        };

        int lo = 0, hi = min(n, m);
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (canFinish(mid)) {
                lo = mid;  // mid works, so every smaller count does too
            } else {
                hi = mid - 1;  // mid is too many, so every bigger count is too
            }
        }
        return lo;
    }
};
