#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignBikes(vector<vector<int>>& workers, vector<vector<int>>& bikes) {
        int n = workers.size(), m = bikes.size();
        // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
        vector<vector<pair<int, int>>> groups;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                int across = abs(workers[i][0] - bikes[j][0]);
                int up = abs(workers[i][1] - bikes[j][1]);
                int distance = across + up;
                while ((int)groups.size() <= distance) groups.push_back({});
                groups[distance].push_back({i, j});
            }
        vector<int> answer(n, -1);
        vector<bool> used(m, false);
        int left = n;
        for (int d = 0; d < (int)groups.size(); d++) {
            for (auto& entry : groups[d]) {
                int worker = entry.first, bike = entry.second;
                bool workerFree = answer[worker] == -1;
                bool bikeFree = !used[bike];
                if (workerFree && bikeFree) {
                    answer[worker] = bike;
                    used[bike] = true;
                    left--;
                }
            }
            if (left == 0) break;
        }
        return answer;
    }
};
