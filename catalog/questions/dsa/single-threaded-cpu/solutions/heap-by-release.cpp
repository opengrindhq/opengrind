#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getOrder(vector<vector<int>>& tasks) {
        int n = tasks.size();
        vector<int> byRelease(n);
        for (int i = 0; i < n; i++) byRelease[i] = i;
        sort(byRelease.begin(), byRelease.end(),
             [&](int a, int b) { return tasks[a][0] < tasks[b][0]; });
        // Min-heap of (duration, number): shortest first, lowest number on a tie.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> ready;
        vector<int> result;
        long long clock = 0;
        int pos = 0;
        while (pos < n || !ready.empty()) {
            // Nobody is waiting: jump to the next release.
            if (ready.empty() && tasks[byRelease[pos]][0] > clock) clock = tasks[byRelease[pos]][0];
            while (pos < n && tasks[byRelease[pos]][0] <= clock) {
                int i = byRelease[pos++];
                ready.push({tasks[i][1], i});
            }
            auto [duration, task] = ready.top();
            ready.pop();
            result.push_back(task);
            long long start = clock;
            clock = start + duration;
        }
        return result;
    }
};
