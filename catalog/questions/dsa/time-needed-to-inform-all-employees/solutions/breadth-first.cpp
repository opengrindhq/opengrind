#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfMinutes(int n, int headId, vector<int>& manager, vector<int>& informTime) {
        vector<vector<int>> reports(n);
        for (int employee = 0; employee < n; employee++) {
            if (manager[employee] != -1) {
                reports[manager[employee]].push_back(employee);
            }
        }
        int latest = 0;
        queue<pair<int, int>> pending;
        pending.push({headId, 0});
        while (!pending.empty()) {
            int boss = pending.front().first;
            int heard = pending.front().second;
            pending.pop();
            latest = max(latest, heard);
            int wait = informTime[boss];
            int passedOn = heard + wait;
            for (int report : reports[boss]) {
                pending.push({report, passedOn});
            }
        }
        return latest;
    }
};
