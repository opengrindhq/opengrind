#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countIslands(int n, int m, vector<vector<int>>& positions) {
        vector<int> parent(n * m, -1);
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        int dr[] = {1, -1, 0, 0};
        int dc[] = {0, 0, 1, -1};
        vector<int> answers;
        int islands = 0;
        for (auto& p : positions) {
            int r = p[0], c = p[1];
            int cell = r * m + c;
            if (parent[cell] == -1) {
                parent[cell] = cell;
                int joins = 0;
                for (int d = 0; d < 4; d++) {
                    int nr = r + dr[d], nc = c + dc[d];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= m) continue;
                    int other = nr * m + nc;
                    if (parent[other] == -1) continue;
                    int a = find(cell), b = find(other);
                    if (a != b) {
                        parent[a] = b;
                        joins++;
                    }
                }
                islands += 1 - joins;
            }
            answers.push_back(islands);
        }
        return answers;
    }
};
