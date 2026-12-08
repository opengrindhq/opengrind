#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaxGridHappiness(int m, int n, int introvertsCount, int extrovertsCount) {
        int I = introvertsCount, E = extrovertsCount;
        const int NONE = -1;
        int width = 1;
        for (int i = 0; i < n - 1; i++) width *= 3;
        int states = width * 3;
        auto newTable = [&]() {
            return vector<vector<vector<int>>>(states, vector<vector<int>>(I + 1, vector<int>(E + 1, NONE)));
        };
        auto best = newTable();
        best[0][0][0] = 0;
        for (int pos = 0; pos < m * n; pos++) {
            int col = pos % n;
            auto nxt = newTable();
            for (int s = 0; s < states; s++) {
                int up = s / width;
                int left = col > 0 ? s % 3 : 0;
                int shifted = (s % width) * 3;
                for (int u = 0; u <= I; u++) {
                    for (int v = 0; v <= E; v++) {
                        int cur = best[s][u][v];
                        if (cur == NONE) continue;
                        nxt[shifted][u][v] = max(nxt[shifted][u][v], cur);
                        if (u < I)
                            nxt[shifted + 1][u + 1][v] = max(nxt[shifted + 1][u + 1][v], cur + placedGain(1, up, left));
                        if (v < E)
                            nxt[shifted + 2][u][v + 1] = max(nxt[shifted + 2][u][v + 1], cur + placedGain(2, up, left));
                    }
                }
            }
            best = nxt;
        }
        int answer = NONE;
        for (auto& grid : best)
            for (auto& row : grid)
                for (int value : row) answer = max(answer, value);
        return answer;
    }

private:
    int placedGain(int kind, int up, int left) {
        int total = kind == 1 ? 120 : 40;
        for (int q : {up, left}) {
            if (q) {
                total += kind == 1 ? -30 : 20;
                total += q == 1 ? -30 : 20;
            }
        }
        return total;
    }
};
