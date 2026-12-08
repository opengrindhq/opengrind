#include <array>
#include <algorithm>
#include <climits>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToReach(vector<vector<int>>& moveTime) {
        int rows = moveTime.size(), cols = moveTime[0].size();
        const long long INF = LLONG_MAX;
        // best[r][c][p]: earliest second in room (r, c) after p moves, counted mod 2.
        vector<vector<array<long long, 2>>> best(rows, vector<array<long long, 2>>(cols, {INF, INF}));
        using State = tuple<long long, int, int, int>;
        priority_queue<State, vector<State>, greater<State>> heap;
        best[0][0][0] = 0;
        heap.push({0, 0, 0, 0});
        const int dr[] = {1, -1, 0, 0};
        const int dc[] = {0, 0, 1, -1};
        while (!heap.empty()) {
            auto [time, r, c, parity] = heap.top();
            heap.pop();
            if (time > best[r][c][parity]) continue;
            if (r == rows - 1 && c == cols - 1) return (int)time;
            long long step = parity == 0 ? 1 : 2;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                long long arrive = max(time, (long long)moveTime[nr][nc]) + step;
                int np = 1 - parity;
                if (arrive < best[nr][nc][np]) {
                    best[nr][nc][np] = arrive;
                    heap.push({arrive, nr, nc, np});
                }
            }
        }
        return -1;
    }
};
