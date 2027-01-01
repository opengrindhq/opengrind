#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countIsolatedLetters(vector<vector<int>>& grid) {
        int m = grid.size(), n = grid[0].size();
        vector<string> letters = {"101111101", "111010111", "111010010"};
        int border[12][2] = {{-1,0},{-1,1},{-1,2},{3,0},{3,1},{3,2},{0,-1},{1,-1},{2,-1},{0,3},{1,3},{2,3}};
        vector<int> counts(3, 0);
        for (int k = 0; k < 3; k++) {
            vector<pair<int, int>> found;  // top-left corners of every block that is letter k
            for (int r = 0; r + 3 <= m; r++) {
                for (int c = 0; c + 3 <= n; c++) {
                    string key;
                    for (int dr = 0; dr < 3; dr++)
                        for (int dc = 0; dc < 3; dc++)
                            key += char('0' + grid[r + dr][c + dc]);
                    if (key == letters[k]) found.push_back({r, c});
                }
            }
            for (auto &[r, c] : found) {
                vector<pair<int, int>> touching;  // the 1s beside the block, at most 12
                for (auto &d : border) {
                    int x = r + d[0], y = c + d[1];
                    if (x >= 0 && x < m && y >= 0 && y < n && grid[x][y] == 1) touching.push_back({x, y});
                }
                if (touching.empty()) counts[k]++;
            }
        }
        return counts;
    }
};
