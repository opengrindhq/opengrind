#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class KnightRoutes {
public:
    KnightRoutes(int rows, int cols) : rows(rows), cols(cols) {}

    int shortestLength(int start, int target) {
        search(start);
        return dist[target];
    }

    vector<int> shortestPath(int start, int target) {
        search(start);
        if (dist[target] < 0) return {};
        vector<int> path = {target};
        while (path.back() != start) path.push_back(parents[path.back()][0]);
        reverse(path.begin(), path.end());
        return path;
    }

    vector<vector<int>> allShortestPaths(int start, int target) {
        search(start);
        vector<vector<int>> result;
        if (dist[target] >= 0) {
            vector<int> backward;
            walk(start, target, backward, result);
        }
        return result;
    }

private:
    int rows, cols;
    vector<int> dist;
    vector<vector<int>> parents;
    const int dr[8] = {1, 2, 2, 1, -1, -2, -2, -1};
    const int dc[8] = {2, 1, -1, -2, -2, -1, 1, 2};

    void search(int start) {
        int size = rows * cols;
        dist.assign(size, -1);
        parents.assign(size, vector<int>());
        dist[start] = 0;
        queue<int> q;
        q.push(start);
        while (!q.empty()) {
            int square = q.front();
            q.pop();
            int r = square / cols, c = square % cols;
            int moves = dist[square] + 1;
            for (int k = 0; k < 8; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                int nxt = nr * cols + nc;
                if (dist[nxt] == -1) {
                    dist[nxt] = moves;
                    parents[nxt].push_back(square);
                    q.push(nxt);
                } else if (dist[nxt] == moves) {
                    parents[nxt].push_back(square);
                }
            }
        }
    }

    void walk(int start, int square, vector<int>& backward, vector<vector<int>>& result) {
        backward.push_back(square);
        if (square == start) {
            result.push_back(vector<int>(backward.rbegin(), backward.rend()));
        } else {
            for (int p : parents[square]) walk(start, p, backward, result);
        }
        backward.pop_back();
    }
};
