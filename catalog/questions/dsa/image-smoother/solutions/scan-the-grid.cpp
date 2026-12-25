#include <cstdlib>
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
                for (int rr = 0; rr < rows; rr++) {
                    for (int cc = 0; cc < cols; cc++) {
                        if (abs(rr - r) <= 1 && abs(cc - c) <= 1) {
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
