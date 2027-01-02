#include <array>
#include <queue>
#include <vector>
using namespace std;

class Solution {
    vector<array<int, 3>> moves;

public:
    Solution() {
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b)
                    for (int sa : {2, -2})
                        for (int sb : {1, -1}) {
                            array<int, 3> d = {0, 0, 0};
                            d[a] = sa;
                            d[b] = sb;
                            moves.push_back(d);
                        }
    }

    int shortestKnightPath(int size, vector<int>& start, vector<int>& target) {
        if (start == target) return 0;
        int n = size;
        vector<int> dist(n * n * n, -1);
        auto idx = [&](int x, int y, int z) { return (x * n + y) * n + z; };
        queue<array<int, 3>> q;
        dist[idx(start[0], start[1], start[2])] = 0;
        q.push({start[0], start[1], start[2]});
        while (!q.empty()) {
            array<int, 3> cur = q.front();
            q.pop();
            int count = dist[idx(cur[0], cur[1], cur[2])] + 1;
            for (auto& m : moves) {
                int x = cur[0] + m[0], y = cur[1] + m[1], z = cur[2] + m[2];
                if (x < 0 || y < 0 || z < 0 || x >= n || y >= n || z >= n) continue;
                int k = idx(x, y, z);
                if (dist[k] != -1) continue;
                dist[k] = count;
                if (x == target[0] && y == target[1] && z == target[2]) return count;
                q.push({x, y, z});
            }
        }
        return -1;
    }
};
