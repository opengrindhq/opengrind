#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(int n, vector<vector<int>>& relations, vector<int>& time) {
        vector<vector<int>> after(n + 1);
        vector<int> waiting(n + 1, 0), readyAt(n + 1, 0);
        for (auto& r : relations) {
            after[r[0]].push_back(r[1]);
            waiting[r[1]]++;
        }
        queue<int> ready;
        for (int c = 1; c <= n; c++) {
            if (waiting[c] == 0) ready.push(c);
        }
        int latest = 0;
        while (!ready.empty()) {
            int course = ready.front();
            ready.pop();
            int finish = readyAt[course] + time[course - 1];
            latest = max(latest, finish);
            for (int next : after[course]) {
                readyAt[next] = max(readyAt[next], finish);
                if (--waiting[next] == 0) ready.push(next);
            }
        }
        return latest;
    }
};
