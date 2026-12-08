#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> assignBikes(vector<vector<int>>& workers, vector<vector<int>>& bikes) {
        int n = workers.size(), m = bikes.size();
        // Pairs grouped by Manhattan distance. Inside a group they stay in worker-then-bike order.
        vector<vector<pair<int, int>>> groups(2000);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                int d = abs(workers[i][0] - bikes[j][0]) + abs(workers[i][1] - bikes[j][1]);
                groups[d].push_back({i, j});
            }
        vector<int> answer(n, -1);
        vector<bool> used(m, false);
        int left = n;
        for (auto& group : groups) {
            for (auto& p : group) {
                int i = p.first, j = p.second;
                if (answer[i] == -1 && !used[j]) {
                    answer[i] = j;
                    used[j] = true;
                    left--;
                }
            }
            if (left == 0) break;
        }
        return answer;
    }
};
