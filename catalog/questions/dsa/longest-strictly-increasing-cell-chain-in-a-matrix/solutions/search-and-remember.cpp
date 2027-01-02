#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    int rows, cols;
    vector<vector<int>> chain;  // longest chain starting at each cell, 0 until it is worked out

    int longestFrom(vector<vector<int>>& mat, int r, int c) {
        if (chain[r][c]) return chain[r][c];
        vector<pair<int, int>> jumps;
        for (int other = 0; other < cols; other++) {
            if (mat[r][other] > mat[r][c]) jumps.push_back({r, other});
        }
        for (int other = 0; other < rows; other++) {
            if (mat[other][c] > mat[r][c]) jumps.push_back({other, c});
        }
        int bestNext = 0;
        for (auto& [nextR, nextC] : jumps) bestNext = max(bestNext, longestFrom(mat, nextR, nextC));
        int length = 1 + bestNext;
        chain[r][c] = length;
        return length;
    }

public:
    int maxIncreasingCells(vector<vector<int>>& mat) {
        rows = mat.size();
        cols = mat[0].size();
        chain.assign(rows, vector<int>(cols, 0));
        int answer = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) answer = max(answer, longestFrom(mat, r, c));
        }
        return answer;
    }
};
