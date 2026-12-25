#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> imageSmoother(vector<vector<int>>& img) {
        int rows = img.size();
        int cols = img[0].size();
        vector<vector<int>> out(rows, vector<int>(cols, 0));
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                vector<pair<int, int>> block;
                for (int dr = -1; dr <= 1; dr++) {
                    for (int dc = -1; dc <= 1; dc++) {
                        int rr = r + dr;
                        int cc = c + dc;
                        if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) {
                            block.push_back({rr, cc});
                        }
                    }
                }
                int total = 0;
                for (auto [rr, cc] : block) total += img[rr][cc];
                int count = block.size();
                out[r][c] = total / count;
            }
        }
        return out;
    }
};
