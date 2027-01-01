#include <climits>
#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToReach(vector<vector<int>>& moveTime) {
        int rows = moveTime.size(), cols = moveTime[0].size();
        vector<vector<long long>> earliest(rows, vector<long long>(cols, LLONG_MAX));
        using State = tuple<long long, int, int>;
        priority_queue<State, vector<State>, greater<State>> queue;
        earliest[0][0] = 0;
        queue.push(State(0, 0, 0));
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        while (!queue.empty()) {
            State top = queue.top();
            queue.pop();
            long long now = get<0>(top);
            int i = get<1>(top), j = get<2>(top);
            if (i == rows - 1 && j == cols - 1) return (int)now;
            if (now > earliest[i][j]) continue;
            for (int d = 0; d < 4; d++) {
                int x = i + dr[d], y = j + dc[d];
                if (x < 0 || x >= rows || y < 0 || y >= cols) continue;
                long long opens = moveTime[x][y];
                long long start = max(now, opens);  // wait until the room opens
                long long arrive = start + 1;       // then spend one second stepping in
                if (arrive < earliest[x][y]) {
                    earliest[x][y] = arrive;
                    queue.push(State(arrive, x, y));
                }
            }
        }
        return -1;
    }
};
