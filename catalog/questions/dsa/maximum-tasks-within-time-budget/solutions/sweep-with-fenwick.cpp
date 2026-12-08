#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTasks(vector<vector<int>>& tasks, int totalTime) {
        int n = tasks.size();
        vector<int> byTime(n), byPos(n);
        iota(byTime.begin(), byTime.end(), 0);
        byPos = byTime;
        sort(byTime.begin(), byTime.end(), [&](int a, int b) { return tasks[a][1] < tasks[b][1]; });
        sort(byPos.begin(), byPos.end(), [&](int a, int b) { return tasks[a][0] < tasks[b][0]; });
        vector<int> rank(n);
        for (int r = 0; r < n; r++) rank[byTime[r]] = r + 1;
        vector<int> countTree(n + 1, 0);
        vector<long long> timeTree(n + 1, 0);
        int top = 1;
        while (top * 2 <= n) top *= 2;
        int best = 0;
        for (int i : byPos) {
            long long duration = tasks[i][1];
            for (int j = rank[i]; j <= n; j += j & -j) {
                countTree[j]++;
                timeTree[j] += duration;
            }
            long long budget = (long long)totalTime - 2LL * tasks[i][0];
            int idx = 0, got = 0;
            long long used = 0;
            for (int step = top; step > 0; step >>= 1) {
                int nxt = idx + step;
                if (nxt <= n && used + timeTree[nxt] <= budget) {
                    idx = nxt;
                    used += timeTree[nxt];
                    got += countTree[nxt];
                }
            }
            best = max(best, got);
        }
        return best;
    }
};
